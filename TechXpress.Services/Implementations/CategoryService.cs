using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations;

/// <summary>
/// Category business service with duplicate-name and delete-protection rules.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<Category>> GetAllCategoriesAsync() =>
        await _unitOfWork.Categories.GetAllAsync();

    public async Task<IReadOnlyList<Category>> GetAllWithProductsAsync() =>
        await _unitOfWork.Categories.GetAllWithProductsAsync();

    public async Task<Category?> GetByIdAsync(int categoryId) =>
        await _unitOfWork.Categories.GetByIdAsync(categoryId);

    public async Task<int> GetTotalCategoriesCountAsync() =>
        await _unitOfWork.Categories.CountAsync();

    public async Task<(bool Success, string Message)> AddCategoryAsync(Category category)
    {
        var exists = await _unitOfWork.Categories.AnyAsync(c => c.Name == category.Name);
        if (exists)
            return (false, "A category with this name already exists.");

        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();
        return (true, "Category added successfully.");
    }

    public async Task<(bool Success, string Message)> UpdateCategoryAsync(Category category)
    {
        var duplicate = await _unitOfWork.Categories.AnyAsync(
            c => c.Name == category.Name && c.CategoryId != category.CategoryId);

        if (duplicate)
            return (false, "Another category with this name already exists.");

        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();
        return (true, "Category updated successfully.");
    }

    public async Task<(bool Success, string Message)> DeleteCategoryAsync(int categoryId)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);
        if (category is null)
            return (false, "Category not found.");

        // Business rule: categories with products cannot be deleted
        if (await _unitOfWork.Categories.HasProductsAsync(categoryId))
            return (false, "Cannot delete a category that contains products.");

        _unitOfWork.Categories.Delete(category);
        await _unitOfWork.SaveChangesAsync();
        return (true, "Category deleted successfully.");
    }
}
