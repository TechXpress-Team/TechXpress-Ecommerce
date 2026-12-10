using System.ComponentModel.DataAnnotations;

namespace TechXpress.Web.Models.Admin;

/// <summary>
/// ViewModel for creating and updating categories in the Admin panel.
/// </summary>
public class CategoryFormViewModel
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(80)]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Description (Optional)")]
    public string? Description { get; set; }

    [StringLength(500)]
    [Display(Name = "Image URL (Optional)")]
    public string? ImageUrl { get; set; }
}
