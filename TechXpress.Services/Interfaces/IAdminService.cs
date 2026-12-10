using TechXpress.Services.DTOs;

namespace TechXpress.Services.Interfaces;

/// <summary>
/// Service providing high-level operational metrics and admin queries.
/// </summary>
public interface IAdminService
{
    Task<AdminDashboardStatsDto> GetDashboardStatsAsync();
}
