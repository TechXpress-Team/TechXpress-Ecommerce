using System.ComponentModel.DataAnnotations;

namespace TechXpress.Data.Entities;

/// <summary>
/// Idempotency log for Stripe webhook/verification events.
/// Prevents duplicate payment confirmation or double stock deduction if Stripe sends an event twice.
/// </summary>
public class ProcessedStripeEvent
{
    [Key]
    [MaxLength(100)]
    public string StripeEventId { get; set; } = string.Empty;

    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
