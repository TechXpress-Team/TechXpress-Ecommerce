using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechXpress.Data.Entities;

/// <summary>
/// Electronic product sold on TechXpress.
/// Uses IsActive for soft-delete so historical orders remain valid.
/// </summary>
public class Product
{
    public int ProductId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(80)]
    public string? Brand { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    // Optional original price before discount, used to show discount badges (e.g., -17%)
    [Column(TypeName = "decimal(18,2)")]
    public decimal? OldPrice { get; set; }

    public int StockQuantity { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    // Optional specifications text displayed on the Product Details tab
    public string? Specifications { get; set; }

    public bool IsActive { get; set; } = true;

    public int CategoryId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Category Category { get; set; } = null!;
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
