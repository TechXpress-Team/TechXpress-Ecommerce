using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TechXpress.Web.Models.Admin;

/// <summary>
/// ViewModel for creating and updating products in the Admin panel.
/// </summary>
public class ProductFormViewModel
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(150)]
    [Display(Name = "Product Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Brand is required.")]
    [StringLength(80)]
    [Display(Name = "Brand")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0.")]
    [Display(Name = "Price (EGP)")]
    public decimal Price { get; set; }

    [Range(0, 1000000, ErrorMessage = "Old price must be positive.")]
    [Display(Name = "Original / Old Price (EGP) (Optional)")]
    public decimal? OldPrice { get; set; }

    [Required(ErrorMessage = "Stock quantity is required.")]
    [Range(0, 100000, ErrorMessage = "Stock quantity cannot be negative.")]
    [Display(Name = "Stock Quantity")]
    public int StockQuantity { get; set; }

    [Display(Name = "Product Image URL")]
    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Specifications (Pipe separated, e.g. RAM:16GB|Storage:512GB)")]
    [StringLength(1000)]
    public string? Specifications { get; set; }

    [Display(Name = "Is Active (Available in store)")]
    public bool IsActive { get; set; } = true;

    public IEnumerable<SelectListItem>? AvailableCategories { get; set; }
}
