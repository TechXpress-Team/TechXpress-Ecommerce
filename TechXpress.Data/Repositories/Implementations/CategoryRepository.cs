using Microsoft.EntityFrameworkCore;
using TechXpress.Data.Context;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;

namespace TechXpress.Data.Repositories.Implementations;

/// <summary>
/// Category repository with product count and delete-guard queries.
/// </summary>
public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Category>> GetAllWithProductsAsync() =>
        await _dbSet
            .Include(c => c.Products.Where(p => p.IsActive))
            .OrderBy(c => c.Name)
            .ToListAsync();

    public async Task<bool> HasProductsAsync(int categoryId) =>
        await _context.Products.AnyAsync(p => p.CategoryId == categoryId);
}
