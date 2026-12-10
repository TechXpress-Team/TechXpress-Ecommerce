using TechXpress.Services.DTOs;

namespace TechXpress.Web.Models.Admin;

/// <summary>
/// ViewModel for the main Admin Dashboard view.
/// </summary>
public class AdminDashboardViewModel
{
    public AdminDashboardStatsDto Stats { get; set; } = new();
}
