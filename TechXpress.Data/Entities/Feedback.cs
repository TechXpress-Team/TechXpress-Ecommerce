using System.ComponentModel.DataAnnotations;
using TechXpress.Data.Constants;

namespace TechXpress.Data.Entities;

/// <summary>
/// Website rating (1-5), written feedback, and improvement suggestion from a logged-in Customer.
/// </summary>
public class Feedback
{
    public int FeedbackId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [MaxLength(20)]
    public string FeedbackType { get; set; } = AppConstants.FeedbackTypes.Rating;

    [MaxLength(1000)]
    public string? Comment { get; set; }

    [MaxLength(1000)]
    public string? Suggestion { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public ApplicationUser User { get; set; } = null!;
}
