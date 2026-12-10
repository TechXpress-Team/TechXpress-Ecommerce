using System.ComponentModel.DataAnnotations;
using TechXpress.Data.Constants;
using TechXpress.Data.Entities;

namespace TechXpress.Web.Models.Support;

/// <summary>
/// ViewModel for submitting rating and feedback for the website,
/// and displaying recent user community feedback.
/// </summary>
public class FeedbackViewModel
{
    [Range(1, 5, ErrorMessage = "Please select a star rating between 1 and 5.")]
    [Display(Name = "Overall Rating")]
    public int Rating { get; set; } = 5;

    [Required(ErrorMessage = "Feedback category is required.")]
    [Display(Name = "Feedback Type")]
    public string FeedbackType { get; set; } = AppConstants.FeedbackTypes.Rating;

    [Display(Name = "Your Comments / Review")]
    [StringLength(1000)]
    public string? Comment { get; set; }

    [Display(Name = "Suggestions for Improvement")]
    [StringLength(1000)]
    public string? Suggestion { get; set; }

    public IReadOnlyList<Feedback>? RecentFeedbacks { get; set; }
}
