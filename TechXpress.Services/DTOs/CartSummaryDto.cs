namespace TechXpress.Services.DTOs;

/// <summary>
/// Overall cart summary with line items, subtotal, promotion discount, and final total.
/// </summary>
public class CartSummaryDto
{
    public List<CartItemDto> Items { get; set; } = new();

    public decimal Subtotal => Items.Sum(i => i.LineTotal);

    public string? AppliedPromoCode { get; set; }

    public decimal DiscountAmount { get; set; }

    public string? DiscountDescription { get; set; }

    public decimal TotalAmount => Math.Max(0, Subtotal - DiscountAmount);

    public int TotalQuantity => Items.Sum(i => i.Quantity);

    public bool IsEmpty => Items.Count == 0;
}
