using Microsoft.AspNetCore.Mvc;
using TechXpress.Services.Interfaces;

namespace TechXpress.Web.Controllers;

/// <summary>
/// Controller for shopping cart management (view cart, add, update quantities, promo codes).
/// Cart items are persisted in session so both visitors and authenticated customers can use it.
/// </summary>
public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    // GET: /Cart
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cart = await _cartService.GetCartAsync();
        return View(cart);
    }

    // POST: /Cart/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        var (success, message) = await _cartService.AddToCartAsync(productId, quantity);

        if (success)
        {
            TempData["Success"] = message;
        }
        else
        {
            TempData["Error"] = message;
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/UpdateQuantity
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
    {
        var (success, message) = await _cartService.UpdateQuantityAsync(productId, quantity);

        if (success)
        {
            TempData["Success"] = message;
        }
        else
        {
            TempData["Error"] = message;
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Remove
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int productId)
    {
        var removed = await _cartService.RemoveFromCartAsync(productId);
        if (removed)
        {
            TempData["Success"] = "Item removed from cart.";
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Clear
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        await _cartService.ClearCartAsync();
        TempData["Success"] = "Your cart has been cleared.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/ApplyPromo
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyPromo(string code)
    {
        var (success, message) = await _cartService.ApplyPromoCodeAsync(code);

        if (success)
        {
            TempData["Success"] = message;
        }
        else
        {
            TempData["Error"] = message;
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/RemovePromo
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemovePromo()
    {
        await _cartService.RemovePromoCodeAsync();
        TempData["Success"] = "Promotion removed.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Cart/Count (Used for live badge update)
    [HttpGet]
    public async Task<IActionResult> Count()
    {
        var count = await _cartService.GetCartItemCountAsync();
        return Json(new { count });
    }
}
