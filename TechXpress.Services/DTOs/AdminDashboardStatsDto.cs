using TechXpress.Data.Entities;

namespace TechXpress.Services.DTOs;

/// <summary>
/// Data transfer object holding key performance indicators for the Admin Dashboard.
/// </summary>
public class AdminDashboardStatsDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrdersCount { get; set; }
    public int TotalProductsCount { get; set; }
    public int TotalCustomersCount { get; set; }
    public IReadOnlyList<Order> RecentOrders { get; set; } = new List<Order>();
    public IReadOnlyList<Product> LowStockProducts { get; set; } = new List<Product>();
}
