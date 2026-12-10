using TechXpress.Data.Entities;

namespace TechXpress.Data.Repositories.Interfaces;

/// <summary>
/// Specific repository for Category operations and product-link checks.
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    Task<IReadOnlyList<Category>> GetAllWithProductsAsync();
    Task<bool> HasProductsAsync(int categoryId);
}
