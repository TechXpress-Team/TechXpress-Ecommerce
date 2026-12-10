using TechXpress.Data.Constants;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;
using TechXpress.Services.DTOs;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations;

/// <summary>
/// Order processing implementation. Coordinates stock updates, promotions, and order persistence
/// atomically using UnitOfWork transactions.
/// </summary>
public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICartService _cartService;

    public OrderService(IUnitOfWork unitOfWork, ICartService cartService)
    {
        _unitOfWork = unitOfWork;
        _cartService = cartService;
    }

    public async Task<OrderResultDto> CreateOrderFromCartAsync(string userId, CheckoutRequestDto dto)
    {
        var cart = await _cartService.GetCartAsync();
        if (cart.IsEmpty)
        {
            return new OrderResultDto
            {
                Success = false,
                Message = "Your cart is empty. Please add items before checking out."
            };
        }

        // Start atomic database transaction
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            // 1. Validate stock and deduct inventory
            foreach (var item in cart.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product == null || !product.IsActive)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return new OrderResultDto
                    {
                        Success = false,
                        Message = $"Product '{item.ProductName}' is no longer available in catalog."
                    };
                }

                if (product.StockQuantity < item.Quantity)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return new OrderResultDto
                    {
                        Success = false,
                        Message = $"Not enough stock for '{product.Name}'. Only {product.StockQuantity} unit(s) remaining."
                    };
                }

                // Deduct stock
                product.StockQuantity -= item.Quantity;
                _unitOfWork.Products.Update(product);
            }

            // 2. Resolve promotion ID if a promo was applied
            int? promotionId = null;
            if (!string.IsNullOrWhiteSpace(cart.AppliedPromoCode))
            {
                var promos = await _unitOfWork.Promotions.FindAsync(p => p.Code == cart.AppliedPromoCode);
                var promo = promos.FirstOrDefault();
                if (promo != null)
                {
                    promotionId = promo.PromotionId;
                }
            }

            // 3. Create the Order entity
            var order = new Order
            {
                UserId = userId,
                PromotionId = promotionId,
                OrderDate = DateTime.UtcNow,
                ShippingName = dto.ShippingName.Trim(),
                ShippingPhone = dto.ShippingPhone.Trim(),
                ShippingAddress = dto.ShippingAddress.Trim(),
                ShippingCity = dto.ShippingCity.Trim(),
                PostalCode = dto.PostalCode?.Trim(),
                Country = string.IsNullOrWhiteSpace(dto.Country) ? "Egypt" : dto.Country.Trim(),
                Subtotal = cart.Subtotal,
                DiscountAmount = cart.DiscountAmount,
                TotalAmount = cart.TotalAmount,
                OrderStatus = AppConstants.OrderStatuses.Pending,
                PaymentStatus = AppConstants.PaymentStatuses.Unpaid
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync(); // Generates order.OrderId

            // 4. Create OrderDetail line items capturing snapshot prices
            foreach (var item in cart.Items)
            {
                var detail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price,
                    LineTotal = item.LineTotal
                };
                await _unitOfWork.OrderDetails.AddAsync(detail);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            // 5. Empty the session cart after successful order creation
            await _cartService.ClearCartAsync();

            return new OrderResultDto
            {
                Success = true,
                OrderId = order.OrderId,
                TotalAmount = order.TotalAmount,
                Message = "Order created successfully. Please complete payment."
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new OrderResultDto
            {
                Success = false,
                Message = $"Failed to create order: {ex.Message}"
            };
        }
    }

    public async Task<IReadOnlyList<Order>> GetCustomerOrdersAsync(string userId)
    {
        return await _unitOfWork.Orders.GetUserOrdersAsync(userId);
    }

    public async Task<Order?> GetOrderDetailsAsync(int orderId, string? userId = null)
    {
        var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);
        if (order != null && userId != null && order.UserId != userId)
        {
            // Do not leak other customer's orders
            return null;
        }

        return order;
    }

    public async Task<IReadOnlyList<Order>> GetAllOrdersForAdminAsync()
    {
        return await _unitOfWork.Orders.GetAllOrdersWithDetailsAsync();
    }

    public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, string newStatus)
    {
        var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);
        if (order == null)
            return (false, "Order not found.");

        if (order.OrderStatus == newStatus)
            return (true, "Order is already in this status.");

        if (!AppConstants.OrderStatuses.AllowedTransitions.TryGetValue(order.OrderStatus, out var allowed) ||
            !allowed.Contains(newStatus))
        {
            return (false, $"Transition from '{order.OrderStatus}' to '{newStatus}' is not allowed.");
        }

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            // Restore product inventory when an order is cancelled
            if (newStatus == AppConstants.OrderStatuses.Cancelled)
            {
                foreach (var detail in order.OrderDetails)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(detail.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += detail.Quantity;
                        _unitOfWork.Products.Update(product);
                    }
                }
            }

            order.OrderStatus = newStatus;
            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return (true, $"Order #{order.OrderId} status updated to {newStatus}.");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return (false, $"Failed to update order status: {ex.Message}");
        }
    }
}
