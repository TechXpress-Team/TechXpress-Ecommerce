using System.ComponentModel.DataAnnotations;

namespace TechXpress.Services.DTOs;

/// <summary>
/// Data transfer object holding customer shipping and contact details for checkout.
/// </summary>
public class CheckoutRequestDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100)]
    public string ShippingName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [StringLength(20)]
    public string ShippingPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Street address is required.")]
    [StringLength(250)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(80)]
    public string ShippingCity { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(80)]
    public string? Country { get; set; } = "Egypt";
}
