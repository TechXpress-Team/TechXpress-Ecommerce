using System.ComponentModel.DataAnnotations;

namespace TechXpress.Data.Entities;

/// <summary>
/// Product category (e.g., Smartphones, Laptops, Cameras).
/// </summary>
public class Category
{
    public int CategoryId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    // Navigation property: one category has many products
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
