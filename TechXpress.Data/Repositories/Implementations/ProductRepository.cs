using Microsoft.EntityFrameworkCore;
using TechXpress.Data.Context;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;

namespace TechXpress.Data.Repositories.Implementations;

/// <summary>
/// Product repository with filtering, search, sorting, and pagination.
/// </summary>
public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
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
        var query = _dbSet.Include(p => p.Category).AsQueryable();

        if (onlyActive)
            query = query.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                (p.Brand != null && p.Brand.Contains(term)) ||
                (p.Description != null && p.Description.Contains(term)));
        }

        if (categoryIds is { Length: > 0 })
            query = query.Where(p => categoryIds.Contains(p.CategoryId));

        if (brands is { Length: > 0 })
            query = query.Where(p => p.Brand != null && brands.Contains(p.Brand));

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        if (!string.IsNullOrWhiteSpace(stockFilter))
        {
            query = stockFilter.ToLower() switch
            {
                "instock" => query.Where(p => p.StockQuantity > 5),
                "lowstock" => query.Where(p => p.StockQuantity > 0 && p.StockQuantity <= 5),
                "outofstock" => query.Where(p => p.StockQuantity == 0),
                _ => query
            };
        }

        query = sortBy?.ToLower() switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            "name" => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.OldPrice.HasValue).ThenByDescending(p => p.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        page = Math.Max(1, page);
        pageSize = Math.Max(1, pageSize);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Product?> GetByIdWithCategoryAsync(int productId) =>
        await _dbSet
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == productId);

    public async Task<IReadOnlyList<Product>> GetFeaturedAsync(int count = 4) =>
        await _dbSet
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.OldPrice.HasValue)
            .ThenByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();

    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync(int threshold = 5, int count = 5) =>
        await _dbSet
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.StockQuantity <= threshold)
            .OrderBy(p => p.StockQuantity)
            .Take(count)
            .ToListAsync();

    public async Task<IReadOnlyList<string>> GetDistinctBrandsAsync() =>
        await _dbSet
            .Where(p => p.IsActive && p.Brand != null && p.Brand != "")
            .Select(p => p.Brand!)
            .Distinct()
            .OrderBy(b => b)
            .ToListAsync();

    public async Task<bool> HasOrderDetailsAsync(int productId) =>
        await _context.OrderDetails.AnyAsync(od => od.ProductId == productId);
}
