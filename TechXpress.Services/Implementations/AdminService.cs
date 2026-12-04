using Microsoft.AspNetCore.Identity;
using TechXpress.Data.Constants;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;
using TechXpress.Services.DTOs;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations;

/// <summary>
/// Implementation of administrative analytics and dashboard metrics.
/// </summary>
public class AdminService : IAdminService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<AdminDashboardStatsDto> GetDashboardStatsAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllOrdersWithDetailsAsync();
        var totalRevenue = orders
            .Where(o => o.PaymentStatus == AppConstants.PaymentStatuses.Paid &&
                        o.OrderStatus != AppConstants.OrderStatuses.Cancelled)
            .Sum(o => o.TotalAmount);

        var totalProducts = await _unitOfWork.Products.CountAsync(p => p.IsActive);
        var customers = await _userManager.GetUsersInRoleAsync(AppConstants.Roles.Customer);
        var recentOrders = await _unitOfWork.Orders.GetRecentOrdersAsync(5);
        var lowStock = await _unitOfWork.Products.GetLowStockProductsAsync(threshold: 5, count: 5);

        return new AdminDashboardStatsDto
        {
            TotalRevenue = totalRevenue,
            TotalOrdersCount = orders.Count,
            TotalProductsCount = totalProducts,
            TotalCustomersCount = customers.Count,
            RecentOrders = recentOrders,
            LowStockProducts = lowStock
        };
    }
}
