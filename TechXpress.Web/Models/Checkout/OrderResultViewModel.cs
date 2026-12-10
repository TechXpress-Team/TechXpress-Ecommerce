using TechXpress.Data.Entities;

namespace TechXpress.Web.Models.Checkout;

/// <summary>
/// ViewModel for checkout result / confirmation screen.
/// </summary>
public class OrderResultViewModel
{
    public Order Order { get; set; } = null!;
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
}
