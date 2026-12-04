using Microsoft.AspNetCore.Mvc;
using TechXpress.Services.Interfaces;
using TechXpress.Web.Models.Products;

namespace TechXpress.Web.Controllers;

/// <summary>
/// Handles public product catalog browsing, searching, filtering, and product details.
/// </summary>
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductsController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(
        string? search,
        int[]? categoryIds,
        string[]? brands,
        decimal? minPrice,
        decimal? maxPrice,
        string sortBy = "popularity",
        int page = 1)
    {
        const int pageSize = 8;

        var (items, totalCount) = await _productService.SearchProductsAsync(
            search: search,
            categoryIds: categoryIds,
            brands: brands,
            minPrice: minPrice,
            maxPrice: maxPrice,
            sortBy: sortBy,
            onlyActive: true,
            page: page,
            pageSize: pageSize);

        var vm = new ProductListViewModel
        {
            Products = items,
            Categories = await _categoryService.GetAllWithProductsAsync(),
            AvailableBrands = await _productService.GetAvailableBrandsAsync(),
            Search = search,
            SelectedCategoryIds = categoryIds ?? Array.Empty<int>(),
            SelectedBrands = brands ?? Array.Empty<string>(),
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            SortBy = sortBy,
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductDetailsAsync(id);
        if (product is null || !product.IsActive)
            return NotFound();

        // Parse "Key:Value|Key:Value" specifications into a dictionary for the Details view
        var specs = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(product.Specifications))
        {
            foreach (var pair in product.Specifications.Split('|', StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = pair.Split(':', 2);
                if (parts.Length == 2)
                    specs[parts[0].Trim()] = parts[1].Trim();
            }
        }

        var vm = new ProductDetailsViewModel
        {
            Product = product,
            Specifications = specs
        };

        return View(vm);
    }
}
