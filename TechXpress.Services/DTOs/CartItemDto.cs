namespace TechXpress.Services.DTOs;

/// <summary>
/// Represents a single product line item stored in the visitor/customer session cart.
/// </summary>
public class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }

    public decimal LineTotal => Price * Quantity;
}
