using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TechXpress.Data.Entities;

/// <summary>
/// Represents a registered user (Customer or Admin) managed by ASP.NET Core Identity.
/// Extends IdentityUser with profile and default shipping details.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Address { get; set; }

    [MaxLength(80)]
    public string? City { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<ContactMessage> ContactMessages { get; set; } = new List<ContactMessage>();
    public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
}
