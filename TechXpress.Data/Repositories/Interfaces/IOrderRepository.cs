using TechXpress.Data.Entities;

namespace TechXpress.Data.Repositories.Interfaces;

/// <summary>
/// Specific repository for Order queries including items, customer, and Stripe payments.
/// </summary>
public interface IOrderRepository : IRepository<Order>
{
    Task<IReadOnlyList<Order>> GetUserOrdersAsync(string userId);
    Task<Order?> GetOrderWithDetailsAsync(int orderId);
    Task<IReadOnlyList<Order>> GetAllOrdersWithDetailsAsync();
    Task<IReadOnlyList<Order>> GetRecentOrdersAsync(int count = 5);
}
