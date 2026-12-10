using System.ComponentModel.DataAnnotations;
using TechXpress.Data.Constants;

namespace TechXpress.Web.Models.Support;

/// <summary>
/// ViewModel for submitting a support/contact message.
/// </summary>
public class ContactViewModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message type is required.")]
    [Display(Name = "Topic")]
    public string MessageType { get; set; } = AppConstants.MessageTypes.Inquiry;

    [Required(ErrorMessage = "Subject is required.")]
    [StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message body is required.")]
    [StringLength(2000)]
    [Display(Name = "Message")]
    public string MessageBody { get; set; } = string.Empty;
}
