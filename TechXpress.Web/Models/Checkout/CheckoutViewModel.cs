using System.ComponentModel.DataAnnotations;
using TechXpress.Services.DTOs;

namespace TechXpress.Web.Models.Checkout;

/// <summary>
/// ViewModel for checkout shipping address form and cart summary.
/// </summary>
public class CheckoutViewModel
{
    [Required(ErrorMessage = "Full Name is required.")]
    [Display(Name = "Full Name")]
    [StringLength(100)]
    public string ShippingName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone Number is required.")]
    [Display(Name = "Phone Number")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20)]
    public string ShippingPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Delivery Address is required.")]
    [Display(Name = "Street Address")]
    [StringLength(250)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [Display(Name = "City")]
    [StringLength(80)]
    public string ShippingCity { get; set; } = string.Empty;

    [Display(Name = "Postal Code (Optional)")]
    [StringLength(20)]
    public string? PostalCode { get; set; }

    [Display(Name = "Country")]
    [StringLength(80)]
    public string Country { get; set; } = "Egypt";

    public CartSummaryDto Cart { get; set; } = new();
}
