using System.ComponentModel.DataAnnotations.Schema;

namespace TechXpress.Data.Entities;

/// <summary>
/// Single line item inside an Order.
/// UnitPrice is captured at purchase time so product price updates do not change past orders.
/// </summary>
public class OrderDetail
{
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }

    // Navigation properties
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
