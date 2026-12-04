using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations;

/// <summary>
/// Product business service. Uses IUnitOfWork so controllers never touch DbContext directly.
/// </summary>
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> SearchProductsAsync(
        string? search = null,
        int[]? categoryIds = null,
        string[]? brands = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? stockFilter = null,
        string? sortBy = null,
        bool onlyActive = true,
        int page = 1,
        int pageSize = 8)
    {
        return await _unitOfWork.Products.GetPagedAsync(
            search, categoryIds, brands, minPrice, maxPrice, stockFilter, sortBy, onlyActive, page, pageSize);
    }

    public async Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(int count = 4) =>
        await _unitOfWork.Products.GetFeaturedAsync(count);

    public async Task<Product?> GetProductDetailsAsync(int productId) =>
        await _unitOfWork.Products.GetByIdWithCategoryAsync(productId);

    public async Task<IReadOnlyList<string>> GetAvailableBrandsAsync() =>
        await _unitOfWork.Products.GetDistinctBrandsAsync();

    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync(int threshold = 5, int count = 5) =>
        await _unitOfWork.Products.GetLowStockProductsAsync(threshold, count);

    public async Task<int> GetTotalProductsCountAsync() =>
        await _unitOfWork.Products.CountAsync(p => p.IsActive);

    public async Task AddProductAsync(Product product)
    {
        product.CreatedAt = DateTime.UtcNow;
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateProductAsync(Product product)
    {
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<(bool Success, string Message)> DeleteProductAsync(int productId)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product is null)
            return (false, "Product not found.");

        // Protect historical orders: soft-delete if linked to OrderDetails, otherwise remove
        if (await _unitOfWork.Products.HasOrderDetailsAsync(productId))
        {
            product.IsActive = false;
            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync();
            return (true, "Product has past orders, so it was archived (hidden from catalog).");
        }

        _unitOfWork.Products.Delete(product);
        await _unitOfWork.SaveChangesAsync();
        return (true, "Product deleted successfully.");
    }
}
