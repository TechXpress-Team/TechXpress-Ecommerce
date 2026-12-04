using System.ComponentModel.DataAnnotations;
using TechXpress.Data.Constants;

namespace TechXpress.Data.Entities;

/// <summary>
/// Support message submitted by a Visitor (LoginSupport only) or Customer (Inquiry / Complaint).
/// UserId is nullable for unauthenticated Visitors.
/// </summary>
public class ContactMessage
{
    [Key]
    public int MessageId { get; set; }

    public string? UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string MessageType { get; set; } = AppConstants.MessageTypes.Inquiry;

    [Required]
    [MaxLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string MessageBody { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsResolved { get; set; } = false;

    // Navigation property
    public ApplicationUser? User { get; set; }
}
