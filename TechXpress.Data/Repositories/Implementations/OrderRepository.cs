using Microsoft.EntityFrameworkCore;
using TechXpress.Data.Context;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;

namespace TechXpress.Data.Repositories.Implementations;

/// <summary>
/// Order repository for customer order history and admin order management.
/// </summary>
public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Order>> GetUserOrdersAsync(string userId) =>
        await _dbSet
            .Include(o => o.OrderDetails)
            .Include(o => o.Payments)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<Order?> GetOrderWithDetailsAsync(int orderId) =>
        await _dbSet
            .Include(o => o.User)
            .Include(o => o.Promotion)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

    public async Task<IReadOnlyList<Order>> GetAllOrdersWithDetailsAsync() =>
        await _dbSet
            .Include(o => o.User)
            .Include(o => o.OrderDetails)
            .Include(o => o.Payments)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<IReadOnlyList<Order>> GetRecentOrdersAsync(int count = 5) =>
        await _dbSet
            .Include(o => o.User)
            .OrderByDescending(o => o.OrderDate)
            .Take(count)
            .ToListAsync();
}
