using TechXpress.Data.Entities;

namespace TechXpress.Services.Interfaces;

/// <summary>
/// Business logic contract for managing Product Categories.
/// </summary>
public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllCategoriesAsync();
    Task<IReadOnlyList<Category>> GetAllWithProductsAsync();
    Task<Category?> GetByIdAsync(int categoryId);
    Task<int> GetTotalCategoriesCountAsync();

    // Admin operations (used in Phase 6)
    Task<(bool Success, string Message)> AddCategoryAsync(Category category);
    Task<(bool Success, string Message)> UpdateCategoryAsync(Category category);
    Task<(bool Success, string Message)> DeleteCategoryAsync(int categoryId);
}
