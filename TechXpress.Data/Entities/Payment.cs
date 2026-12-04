using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechXpress.Data.Constants;

namespace TechXpress.Data.Entities;

/// <summary>
/// Represents one Stripe payment attempt for an Order.
/// An order can have multiple Payment rows if a customer retries after a failed attempt.
/// </summary>
public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    [Required]
    [MaxLength(100)]
    public string StripePaymentIntentId { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(3)]
    public string Currency { get; set; } = "EGP";

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = AppConstants.PaymentAttemptStatuses.Pending;

    [MaxLength(300)]
    public string? FailureReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PaidAt { get; set; }

    // Navigation property
    public Order Order { get; set; } = null!;
}
