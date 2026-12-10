using System.ComponentModel.DataAnnotations;

namespace TechXpress.Web.Models.Account;

/// <summary>
/// ViewModel for viewing and updating customer profile and shipping details.
/// </summary>
public class ProfileViewModel
{
    [Required(ErrorMessage = "Full Name is required.")]
    [Display(Name = "Full Name")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Phone Number")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Default Address")]
    [StringLength(200)]
    public string? Address { get; set; }

    [Display(Name = "City")]
    [StringLength(80)]
    public string? City { get; set; }

    public DateTime MemberSince { get; set; }
    public int TotalOrders { get; set; }
}
