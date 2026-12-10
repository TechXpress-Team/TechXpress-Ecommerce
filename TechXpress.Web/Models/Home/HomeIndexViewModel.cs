using TechXpress.Data.Entities;

namespace TechXpress.Web.Models.Home;

public class HomeIndexViewModel
{
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public IReadOnlyList<Product> FeaturedProducts { get; set; } = Array.Empty<Product>();
}
