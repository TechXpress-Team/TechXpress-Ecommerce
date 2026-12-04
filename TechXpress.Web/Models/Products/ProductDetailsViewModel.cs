using TechXpress.Data.Entities;

namespace TechXpress.Web.Models.Products;

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public Dictionary<string, string> Specifications { get; set; } = new();
}
