using TechXpress.Data.Entities;

namespace TechXpress.Services.Interfaces;

/// <summary>
/// Business logic contract for browsing, searching, filtering, and managing Products.
/// </summary>
public interface IProductService
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)> SearchProductsAsync(
        string? search = null,
        int[]? categoryIds = null,
        string[]? brands = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? stockFilter = null,
        string? sortBy = null,
        bool onlyActive = true,
        int page = 1,
        int pageSize = 8);

    Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(int count = 4);
    Task<Product?> GetProductDetailsAsync(int productId);
    Task<IReadOnlyList<string>> GetAvailableBrandsAsync();
    Task<IReadOnlyList<Product>> GetLowStockProductsAsync(int threshold = 5, int count = 5);
    Task<int> GetTotalProductsCountAsync();

    // Admin operations (used in Phase 6)
    Task AddProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task<(bool Success, string Message)> DeleteProductAsync(int productId);
}
