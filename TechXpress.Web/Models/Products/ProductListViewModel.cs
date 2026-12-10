using TechXpress.Data.Entities;

namespace TechXpress.Web.Models.Products;

public class ProductListViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = Array.Empty<Product>();
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public IReadOnlyList<string> AvailableBrands { get; set; } = Array.Empty<string>();

    // Active filters
    public string? Search { get; set; }
    public int[] SelectedCategoryIds { get; set; } = Array.Empty<int>();
    public string[] SelectedBrands { get; set; } = Array.Empty<string>();
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "popularity";

    // Pagination
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 8;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
