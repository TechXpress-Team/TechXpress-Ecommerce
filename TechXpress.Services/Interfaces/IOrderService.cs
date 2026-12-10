using TechXpress.Data.Entities;
using TechXpress.Services.DTOs;

namespace TechXpress.Services.Interfaces;

/// <summary>
/// Business service for customer orders and checkout transactions.
/// Handles atomic stock validation & deduction, order retrieval, and admin status updates.
/// </summary>
public interface IOrderService
{
    Task<OrderResultDto> CreateOrderFromCartAsync(string userId, CheckoutRequestDto dto);
    Task<IReadOnlyList<Order>> GetCustomerOrdersAsync(string userId);
    Task<Order?> GetOrderDetailsAsync(int orderId, string? userId = null);
    Task<IReadOnlyList<Order>> GetAllOrdersForAdminAsync();
    Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, string newStatus);
}
