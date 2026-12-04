using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechXpress.Data.Constants;

namespace TechXpress.Data.Entities;

/// <summary>
/// Customer order created at checkout.
/// Stores snapshot totals and shipping info so future price/profile edits do not alter past orders.
/// </summary>
public class Order
{
    public int OrderId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int? PromotionId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(100)]
    public string ShippingName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string ShippingPhone { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string ShippingCity { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    [MaxLength(80)]
    public string? Country { get; set; } = "Egypt";

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Required]
    [MaxLength(20)]
    public string OrderStatus { get; set; } = AppConstants.OrderStatuses.Pending;

    [Required]
    [MaxLength(20)]
    public string PaymentStatus { get; set; } = AppConstants.PaymentStatuses.Unpaid;

    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public Promotion? Promotion { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
