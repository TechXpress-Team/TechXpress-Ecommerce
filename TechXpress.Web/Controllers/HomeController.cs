using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TechXpress.Services.Interfaces;
using TechXpress.Web.Models;
using TechXpress.Web.Models.Home;

namespace TechXpress.Web.Controllers;

/// <summary>
/// Public storefront homepage and shared error/access-denied views.
/// </summary>
public class HomeController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public HomeController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeIndexViewModel
        {
            Categories = await _categoryService.GetAllCategoriesAsync(),
            FeaturedProducts = await _productService.GetFeaturedProductsAsync(4)
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Terms()
    {
        return View();
    }

    public IActionResult Shipping()
    {
        return View();
    }

    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
