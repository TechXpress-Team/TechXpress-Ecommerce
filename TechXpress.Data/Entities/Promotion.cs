using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechXpress.Data.Constants;

namespace TechXpress.Data.Entities;

/// <summary>
/// Discount rule or promo code that can be applied automatically or via code.
/// </summary>
public class Promotion
{
    public int PromotionId { get; set; }

    [Required]
    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string DiscountType { get; set; } = AppConstants.DiscountTypes.Percentage;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountValue { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MinOrderAmount { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation property
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    /// <summary>
    /// Checks whether this promotion is currently active and valid for the given cart subtotal.
    /// </summary>
    public bool IsValidFor(decimal subtotal, DateTime? now = null)
    {
        var currentTime = now ?? DateTime.UtcNow;
        if (!IsActive || currentTime < StartDate || currentTime > EndDate)
            return false;

        if (MinOrderAmount.HasValue && subtotal < MinOrderAmount.Value)
            return false;

        return subtotal > 0;
    }

    /// <summary>
    /// Calculates the EGP discount amount for the given subtotal.
    /// </summary>
    public decimal CalculateDiscount(decimal subtotal)
    {
        if (!IsValidFor(subtotal))
            return 0;

        decimal discount = DiscountType == AppConstants.DiscountTypes.Percentage
            ? Math.Round(subtotal * (DiscountValue / 100m), 2)
            : DiscountValue;

        // Discount can never exceed the subtotal
        return Math.Min(discount, subtotal);
    }
}
