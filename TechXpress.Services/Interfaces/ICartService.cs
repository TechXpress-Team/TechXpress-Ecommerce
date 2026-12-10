using TechXpress.Services.DTOs;

namespace TechXpress.Services.Interfaces;

/// <summary>
/// Business service for shopping cart stored in ASP.NET Core Session.
/// Handles adding, updating quantities against live stock, and applying discounts.
/// </summary>
public interface ICartService
{
    Task<CartSummaryDto> GetCartAsync();
    Task<(bool Success, string Message)> AddToCartAsync(int productId, int quantity);
    Task<(bool Success, string Message)> UpdateQuantityAsync(int productId, int quantity);
    Task<bool> RemoveFromCartAsync(int productId);
    Task ClearCartAsync();
    Task<(bool Success, string Message)> ApplyPromoCodeAsync(string code);
    Task RemovePromoCodeAsync();
    Task<int> GetCartItemCountAsync();
}
