using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechXpress.Data.Constants;
using TechXpress.Data.Entities;
using TechXpress.Services.DTOs;
using TechXpress.Services.Interfaces;
using TechXpress.Web.Models.Checkout;

namespace TechXpress.Web.Controllers;

/// <summary>
/// Handles checkout flow: shipping address entry, order placement,
/// payment simulation (Stripe Elements / Test Card / Retry), and final order confirmation.
/// Protected by [Authorize] so orders are always tied to an authenticated customer.
/// </summary>
[Authorize]
public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CheckoutController(
        ICartService cartService,
        IOrderService orderService,
        IPaymentService paymentService,
        UserManager<ApplicationUser> userManager)
    {
        _cartService = cartService;
        _orderService = orderService;
        _paymentService = paymentService;
        _userManager = userManager;
    }

    // GET: /Checkout
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cart = await _cartService.GetCartAsync();
        if (cart.IsEmpty)
        {
            TempData["Error"] = "Your cart is empty. Please add items before checking out.";
            return RedirectToAction("Index", "Cart");
        }

        var user = await _userManager.GetUserAsync(User);
        var model = new CheckoutViewModel
        {
            ShippingName = user?.FullName ?? string.Empty,
            ShippingPhone = user?.PhoneNumber ?? string.Empty,
            ShippingAddress = user?.Address ?? string.Empty,
            ShippingCity = user?.City ?? string.Empty,
            Country = "Egypt",
            Cart = cart
        };

        return View(model);
    }

    // POST: /Checkout/PlaceOrder
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        var cart = await _cartService.GetCartAsync();
        model.Cart = cart;

        if (cart.IsEmpty)
        {
            TempData["Error"] = "Your cart is empty. Please add items before checking out.";
            return RedirectToAction("Index", "Cart");
        }

        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var dto = new CheckoutRequestDto
        {
            ShippingName = model.ShippingName,
            ShippingPhone = model.ShippingPhone,
            ShippingAddress = model.ShippingAddress,
            ShippingCity = model.ShippingCity,
            PostalCode = model.PostalCode,
            Country = model.Country
        };

        var result = await _orderService.CreateOrderFromCartAsync(user.Id, dto);

        if (!result.Success)
        {
            TempData["Error"] = result.Message;
            return View("Index", model);
        }

        TempData["Success"] = "Order placed! Please choose your payment method to complete.";
        return RedirectToAction(nameof(Payment), new { orderId = result.OrderId!.Value });
    }

    // GET: /Checkout/Payment/{orderId}
    [HttpGet]
    public async Task<IActionResult> Payment(int orderId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var order = await _orderService.GetOrderDetailsAsync(orderId, user.Id);
        if (order == null)
        {
            return NotFound("Order not found.");
        }

        if (order.PaymentStatus == AppConstants.PaymentStatuses.Paid)
        {
            return RedirectToAction(nameof(Result), new { orderId });
        }

        var lastPayment = order.Payments.OrderByDescending(p => p.CreatedAt).FirstOrDefault();
        var hasFailed = lastPayment != null && lastPayment.Status == AppConstants.PaymentAttemptStatuses.Failed;

        var model = new PaymentViewModel
        {
            OrderId = order.OrderId,
            OrderTotal = order.TotalAmount,
            ShippingName = order.ShippingName,
            ShippingAddress = order.ShippingAddress,
            ShippingCity = order.ShippingCity,
            Order = order,
            HasFailedAttempt = hasFailed,
            FailureReason = hasFailed ? lastPayment?.FailureReason : null
        };

        return View(model);
    }

    // POST: /Checkout/ProcessPayment
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessPayment(PaymentViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var order = await _orderService.GetOrderDetailsAsync(model.OrderId, user.Id);
        if (order == null)
        {
            return NotFound("Order not found.");
        }

        var dto = new ProcessPaymentDto
        {
            OrderId = model.OrderId,
            PaymentMethod = model.PaymentMethod,
            CardNumber = model.CardNumber,
            CardHolder = model.CardHolder,
            CardExpiry = model.CardExpiry,
            Cvv = model.Cvv,
            SimulateFailure = model.SimulateFailure
        };

        var (success, message, _) = await _paymentService.ProcessPaymentAsync(dto);

        if (success)
        {
            TempData["Success"] = message;
            return RedirectToAction(nameof(Result), new { orderId = model.OrderId });
        }
        else
        {
            TempData["Error"] = message;
            return RedirectToAction(nameof(Payment), new { orderId = model.OrderId });
        }
    }

    // GET: /Checkout/Result/{orderId}
    [HttpGet]
    public async Task<IActionResult> Result(int orderId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var order = await _orderService.GetOrderDetailsAsync(orderId, user.Id);
        if (order == null)
        {
            return NotFound("Order not found.");
        }

        var isPaid = order.PaymentStatus == AppConstants.PaymentStatuses.Paid;
        var model = new OrderResultViewModel
        {
            Order = order,
            IsSuccess = isPaid,
            Message = isPaid
                ? "Your order has been placed and payment confirmed successfully!"
                : "Payment is pending or was declined. You can retry paying anytime."
        };

        return View(model);
    }
}
