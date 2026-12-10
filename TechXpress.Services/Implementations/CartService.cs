using System.Text.Json;
using Microsoft.AspNetCore.Http;
using TechXpress.Data.Constants;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;
using TechXpress.Services.DTOs;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations;

/// <summary>
/// Session-backed shopping cart service.
/// Stores cart line items and applied promo codes in ASP.NET Core Session state (as JSON).
/// Validates stock availability against the database on each add/update operation.
/// </summary>
public class CartService : ICartService
{
    private const string CartSessionKey = "TechXpress_Cart";
    private const string PromoSessionKey = "TechXpress_PromoCode";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
    {
        _httpContextAccessor = httpContextAccessor;
        _unitOfWork = unitOfWork;
    }

    private ISession Session => _httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Session is not available in current HttpContext.");

    public async Task<CartSummaryDto> GetCartAsync()
    {
        var items = GetCartItemsFromSession();
        var summary = new CartSummaryDto();

        if (items.Count == 0)
        {
            return summary;
        }

        // Refresh product prices and stock from the database
        var validatedItems = new List<CartItemDto>();
        foreach (var item in items)
        {
            var product = await _unitOfWork.Products.GetByIdWithCategoryAsync(item.ProductId);
            if (product != null && product.IsActive && product.StockQuantity > 0)
            {
                // Adjust quantity if stock dropped below cart quantity
                var qty = Math.Min(item.Quantity, product.StockQuantity);
                validatedItems.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    CategoryName = product.Category?.Name ?? "Electronics",
                    Price = product.Price,
                    OldPrice = product.OldPrice,
                    ImageUrl = string.IsNullOrWhiteSpace(product.ImageUrl) ? "/images/hero-electronics.jpg" : product.ImageUrl,
                    Quantity = qty,
                    StockQuantity = product.StockQuantity
                });
            }
        }

        // Save updated items back to session in case prices or stock changed
        SaveCartItemsToSession(validatedItems);
        summary.Items = validatedItems;

        if (summary.IsEmpty)
        {
            return summary;
        }

        decimal subtotal = summary.Subtotal;
        var appliedPromoCode = Session.GetString(PromoSessionKey);

        // Check user-applied promo code
        Promotion? activePromo = null;
        if (!string.IsNullOrWhiteSpace(appliedPromoCode))
        {
            var promos = await _unitOfWork.Promotions.FindAsync(p => p.Code == appliedPromoCode && p.IsActive);
            activePromo = promos.FirstOrDefault();
            if (activePromo != null && activePromo.IsValidFor(subtotal))
            {
                summary.AppliedPromoCode = activePromo.Code;
                summary.DiscountAmount = activePromo.CalculateDiscount(subtotal);
                summary.DiscountDescription = activePromo.DiscountType == AppConstants.DiscountTypes.Percentage
                    ? $"{activePromo.DiscountValue:0}% discount applied"
                    : $"EGP {activePromo.DiscountValue:N0} discount applied";
            }
            else
            {
                // Code no longer valid for this subtotal
                Session.Remove(PromoSessionKey);
            }
        }

        // Check if an automatic promotion (e.g. AUTO5000 for subtotal >= 50,000) yields better savings
        if (summary.DiscountAmount == 0)
        {
            var autoPromos = await _unitOfWork.Promotions.FindAsync(p => p.IsActive && p.Code.StartsWith("AUTO"));
            var bestAutoPromo = autoPromos
                .Where(p => p.IsValidFor(subtotal))
                .OrderByDescending(p => p.CalculateDiscount(subtotal))
                .FirstOrDefault();

            if (bestAutoPromo != null)
            {
                summary.AppliedPromoCode = bestAutoPromo.Code;
                summary.DiscountAmount = bestAutoPromo.CalculateDiscount(subtotal);
                summary.DiscountDescription = $"Automatic order discount of EGP {summary.DiscountAmount:N0} applied";
            }
        }

        return summary;
    }

    public async Task<(bool Success, string Message)> AddToCartAsync(int productId, int quantity)
    {
        if (quantity <= 0) quantity = 1;

        var product = await _unitOfWork.Products.GetByIdWithCategoryAsync(productId);
        if (product == null || !product.IsActive)
            return (false, "Product not found or is currently unavailable.");

        if (product.StockQuantity <= 0)
            return (false, "Sorry, this product is out of stock.");

        var items = GetCartItemsFromSession();
        var existing = items.FirstOrDefault(i => i.ProductId == productId);

        int requestedTotalQty = (existing?.Quantity ?? 0) + quantity;
        if (requestedTotalQty > product.StockQuantity)
        {
            return (false, $"Only {product.StockQuantity} units are available in stock.");
        }

        if (existing != null)
        {
            existing.Quantity = requestedTotalQty;
        }
        else
        {
            items.Add(new CartItemDto
            {
                ProductId = product.ProductId,
                ProductName = product.Name,
                CategoryName = product.Category?.Name ?? "Electronics",
                Price = product.Price,
                OldPrice = product.OldPrice,
                ImageUrl = string.IsNullOrWhiteSpace(product.ImageUrl) ? "/images/hero-electronics.jpg" : product.ImageUrl,
                Quantity = quantity,
                StockQuantity = product.StockQuantity
            });
        }

        SaveCartItemsToSession(items);
        return (true, $"{product.Name} added to cart.");
    }

    public async Task<(bool Success, string Message)> UpdateQuantityAsync(int productId, int quantity)
    {
        var items = GetCartItemsFromSession();
        var existing = items.FirstOrDefault(i => i.ProductId == productId);

        if (existing == null)
            return (false, "Product not in cart.");

        if (quantity <= 0)
        {
            items.Remove(existing);
            SaveCartItemsToSession(items);
            return (true, "Item removed from cart.");
        }

        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null || !product.IsActive)
        {
            items.Remove(existing);
            SaveCartItemsToSession(items);
            return (false, "Product is no longer available.");
        }

        if (quantity > product.StockQuantity)
        {
            existing.Quantity = product.StockQuantity;
            SaveCartItemsToSession(items);
            return (false, $"Only {product.StockQuantity} units available. Quantity adjusted to max stock.");
        }

        existing.Quantity = quantity;
        SaveCartItemsToSession(items);
        return (true, "Cart updated successfully.");
    }

    public Task<bool> RemoveFromCartAsync(int productId)
    {
        var items = GetCartItemsFromSession();
        var countBefore = items.Count;
        items.RemoveAll(i => i.ProductId == productId);
        if (items.Count != countBefore)
        {
            SaveCartItemsToSession(items);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public Task ClearCartAsync()
    {
        Session.Remove(CartSessionKey);
        Session.Remove(PromoSessionKey);
        return Task.CompletedTask;
    }

    public async Task<(bool Success, string Message)> ApplyPromoCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, "Please enter a promo code.");

        var cleanCode = code.Trim().ToUpperInvariant();
        var promos = await _unitOfWork.Promotions.FindAsync(p => p.Code == cleanCode && p.IsActive);
        var promo = promos.FirstOrDefault();

        if (promo == null)
            return (false, "Invalid promo code.");

        var cart = await GetCartAsync();
        if (cart.IsEmpty)
            return (false, "Your cart is empty.");

        if (!promo.IsValidFor(cart.Subtotal))
        {
            if (promo.MinOrderAmount.HasValue && cart.Subtotal < promo.MinOrderAmount.Value)
                return (false, $"Minimum order of EGP {promo.MinOrderAmount.Value:N0} required for this coupon.");

            return (false, "This promo code is expired or inactive.");
        }

        Session.SetString(PromoSessionKey, promo.Code);
        return (true, $"Coupon '{promo.Code}' applied successfully!");
    }

    public Task RemovePromoCodeAsync()
    {
        Session.Remove(PromoSessionKey);
        return Task.CompletedTask;
    }

    public Task<int> GetCartItemCountAsync()
    {
        var items = GetCartItemsFromSession();
        return Task.FromResult(items.Sum(i => i.Quantity));
    }

    // --- Private Session Helpers ---
    private List<CartItemDto> GetCartItemsFromSession()
    {
        var json = Session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(json))
            return new List<CartItemDto>();

        try
        {
            return JsonSerializer.Deserialize<List<CartItemDto>>(json) ?? new List<CartItemDto>();
        }
        catch
        {
            return new List<CartItemDto>();
        }
    }

    private void SaveCartItemsToSession(List<CartItemDto> items)
    {
        var json = JsonSerializer.Serialize(items);
        Session.SetString(CartSessionKey, json);
    }
}
