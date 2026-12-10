using TechXpress.Data.Entities;

namespace TechXpress.Data.Repositories.Interfaces;

/// <summary>
/// Specific repository for Product queries such as search, filtering, sorting, and pagination.
/// </summary>
public interface IProductRepository : IRepository<Product>
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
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

    Task<Product?> GetByIdWithCategoryAsync(int productId);
    Task<IReadOnlyList<Product>> GetFeaturedAsync(int count = 4);
    Task<IReadOnlyList<Product>> GetLowStockProductsAsync(int threshold = 5, int count = 5);
    Task<IReadOnlyList<string>> GetDistinctBrandsAsync();
    Task<bool> HasOrderDetailsAsync(int productId);
}
