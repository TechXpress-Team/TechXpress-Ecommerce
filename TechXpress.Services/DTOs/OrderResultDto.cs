namespace TechXpress.Services.DTOs;

/// <summary>
/// Result returned after attempting to create an order from the cart.
/// </summary>
public class OrderResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public decimal TotalAmount { get; set; }
}
