using System.ComponentModel.DataAnnotations;
using TechXpress.Data.Entities;

namespace TechXpress.Web.Models.Checkout;

/// <summary>
/// ViewModel for payment screen (Stripe test / card simulation / retry).
/// </summary>
public class PaymentViewModel
{
    public int OrderId { get; set; }
    public decimal OrderTotal { get; set; }
    public string ShippingName { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;

    public Order? Order { get; set; }

    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = "Card";

    [Display(Name = "Cardholder Name")]
    public string? CardHolder { get; set; } = "Sara Ahmed";

    [Display(Name = "Card Number")]
    public string? CardNumber { get; set; } = "4242 4242 4242 4242";

    [Display(Name = "Expiration (MM/YY)")]
    public string? CardExpiry { get; set; } = "12/28";

    [Display(Name = "CVV")]
    public string? Cvv { get; set; } = "123";

    public bool SimulateFailure { get; set; }

    public bool HasFailedAttempt { get; set; }
    public string? FailureReason { get; set; }
}
