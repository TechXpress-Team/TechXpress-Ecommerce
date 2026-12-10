using TechXpress.Data.Entities;

namespace TechXpress.Web.Models.Admin;

/// <summary>
/// ViewModel for Admin order inspection and status transition management.
/// </summary>
public class AdminOrderDetailsViewModel
{
    public Order Order { get; set; } = null!;
    public string[] AllowedNextStatuses { get; set; } = Array.Empty<string>();
}
