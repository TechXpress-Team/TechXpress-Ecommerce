using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechXpress.Data.Constants;
using TechXpress.Data.Entities;
using TechXpress.Services.Interfaces;
using TechXpress.Web.Models.Admin;

namespace TechXpress.Web.Controllers;

/// <summary>
/// Administration control panel for product catalog, categories, customer orders,
/// support inquiries, customer feedback, and business KPIs.
/// Strictly restricted to users with the Admin role.
/// </summary>
[Authorize(Roles = AppConstants.Roles.Admin)]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IOrderService _orderService;
    private readonly ISupportService _supportService;

    public AdminController(
        IAdminService adminService,
        IProductService productService,
        ICategoryService categoryService,
        IOrderService orderService,
        ISupportService supportService)
    {
        _adminService = adminService;
        _productService = productService;
        _categoryService = categoryService;
        _orderService = orderService;
        _supportService = supportService;
    }

    // ==========================================
    // 1. Dashboard
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var stats = await _adminService.GetDashboardStatsAsync();
        return View(new AdminDashboardViewModel { Stats = stats });
    }

    // ==========================================
    // 2. Product Management
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Products()
    {
        var (products, _) = await _productService.SearchProductsAsync(onlyActive: false, pageSize: 1000);
        ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> CreateProduct()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        var model = new ProductFormViewModel
        {
            AvailableCategories = categories.Select(c => new SelectListItem(c.Name, c.CategoryId.ToString()))
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            model.AvailableCategories = categories.Select(c => new SelectListItem(c.Name, c.CategoryId.ToString()));
            return View(model);
        }

        var product = new Product
        {
            Name = model.Name.Trim(),
            CategoryId = model.CategoryId,
            Brand = model.Brand.Trim(),
            Price = model.Price,
            OldPrice = model.OldPrice,
            StockQuantity = model.StockQuantity,
            ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? "/images/hero-electronics.jpg" : model.ImageUrl.Trim(),
            Description = model.Description.Trim(),
            Specifications = model.Specifications?.Trim(),
            IsActive = model.IsActive
        };

        await _productService.AddProductAsync(product);
        TempData["Success"] = $"Product '{product.Name}' created successfully.";
        return RedirectToAction(nameof(Products));
    }

    [HttpGet]
    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await _productService.GetProductDetailsAsync(id);
        if (product == null)
            return NotFound("Product not found.");

        var categories = await _categoryService.GetAllCategoriesAsync();
        var model = new ProductFormViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            CategoryId = product.CategoryId,
            Brand = product.Brand ?? string.Empty,
            Price = product.Price,
            OldPrice = product.OldPrice,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            Description = product.Description ?? string.Empty,
            Specifications = product.Specifications,
            IsActive = product.IsActive,
            AvailableCategories = categories.Select(c => new SelectListItem(c.Name, c.CategoryId.ToString(), c.CategoryId == product.CategoryId))
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            model.AvailableCategories = categories.Select(c => new SelectListItem(c.Name, c.CategoryId.ToString(), c.CategoryId == model.CategoryId));
            return View(model);
        }

        var product = await _productService.GetProductDetailsAsync(model.ProductId);
        if (product == null)
            return NotFound("Product not found.");

        product.Name = model.Name.Trim();
        product.CategoryId = model.CategoryId;
        product.Brand = model.Brand.Trim();
        product.Price = model.Price;
        product.OldPrice = model.OldPrice;
        product.StockQuantity = model.StockQuantity;
        product.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? "/images/hero-electronics.jpg" : model.ImageUrl.Trim();
        product.Description = model.Description.Trim();
        product.Specifications = model.Specifications?.Trim();
        product.IsActive = model.IsActive;

        await _productService.UpdateProductAsync(product);
        TempData["Success"] = $"Product '{product.Name}' updated successfully.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var (success, message) = await _productService.DeleteProductAsync(id);
        if (success)
            TempData["Success"] = message;
        else
            TempData["Error"] = message;

        return RedirectToAction(nameof(Products));
    }

    // ==========================================
    // 3. Category Management
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Categories()
    {
        var categories = await _categoryService.GetAllWithProductsAsync();
        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please provide a valid category name.";
            return RedirectToAction(nameof(Categories));
        }

        var category = new Category
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            ImageUrl = model.ImageUrl?.Trim()
        };

        var (success, message) = await _categoryService.AddCategoryAsync(category);
        if (success)
            TempData["Success"] = message;
        else
            TempData["Error"] = message;

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Invalid category data.";
            return RedirectToAction(nameof(Categories));
        }

        var category = await _categoryService.GetByIdAsync(model.CategoryId);
        if (category == null)
        {
            TempData["Error"] = "Category not found.";
            return RedirectToAction(nameof(Categories));
        }

        category.Name = model.Name.Trim();
        category.Description = model.Description?.Trim();
        category.ImageUrl = model.ImageUrl?.Trim();

        var (success, message) = await _categoryService.UpdateCategoryAsync(category);
        if (success)
            TempData["Success"] = message;
        else
            TempData["Error"] = message;

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var (success, message) = await _categoryService.DeleteCategoryAsync(id);
        if (success)
            TempData["Success"] = message;
        else
            TempData["Error"] = message;

        return RedirectToAction(nameof(Categories));
    }

    // ==========================================
    // 4. Order Management
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Orders(string? status = null)
    {
        var allOrders = await _orderService.GetAllOrdersForAdminAsync();
        ViewBag.TotalOrdersCount = allOrders.Count;

        var orders = allOrders;
        if (!string.IsNullOrWhiteSpace(status))
        {
            orders = allOrders.Where(o => o.OrderStatus.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        ViewBag.SelectedStatus = status;
        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await _orderService.GetOrderDetailsAsync(id);
        if (order == null)
            return NotFound("Order not found.");

        string[] nextStatuses = Array.Empty<string>();
        if (AppConstants.OrderStatuses.AllowedTransitions.TryGetValue(order.OrderStatus, out var transitions))
        {
            nextStatuses = transitions;
        }

        var model = new AdminOrderDetailsViewModel
        {
            Order = order,
            AllowedNextStatuses = nextStatuses
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, string newStatus)
    {
        var (success, message) = await _orderService.UpdateOrderStatusAsync(orderId, newStatus);
        if (success)
            TempData["Success"] = message;
        else
            TempData["Error"] = message;

        return RedirectToAction(nameof(OrderDetails), new { id = orderId });
    }

    // ==========================================
    // 5. Customer Feedback & Support Messages
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Feedbacks()
    {
        var feedbacks = await _supportService.GetAllFeedbacksAsync();
        return View(feedbacks.OrderByDescending(f => f.CreatedAt).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Messages()
    {
        var messages = await _supportService.GetAllContactMessagesAsync();
        return View(messages.OrderByDescending(m => m.CreatedAt).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResolveMessage(int messageId)
    {
        var resolved = await _supportService.ResolveContactMessageAsync(messageId);
        if (resolved)
            TempData["Success"] = "Message marked as resolved.";
        else
            TempData["Error"] = "Message could not be found.";

        return RedirectToAction(nameof(Messages));
    }
}
