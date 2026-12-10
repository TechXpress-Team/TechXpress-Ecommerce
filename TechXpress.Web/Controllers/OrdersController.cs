using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechXpress.Data.Entities;
using TechXpress.Services.Interfaces;

namespace TechXpress.Web.Controllers;

/// <summary>
/// Allows authenticated customers to view their past orders, check fulfillment status,
/// view item details, and track timeline status.
/// </summary>
[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrdersController(IOrderService orderService, UserManager<ApplicationUser> userManager)
    {
        _orderService = orderService;
        _userManager = userManager;
    }

    // GET: /Orders
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var orders = await _orderService.GetCustomerOrdersAsync(user.Id);
        return View(orders);
    }

    // GET: /Orders/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // Admin can view any order, normal user can only view their own
        bool isAdmin = User.IsInRole(TechXpress.Data.Constants.AppConstants.Roles.Admin);
        var order = await _orderService.GetOrderDetailsAsync(id, isAdmin ? null : user.Id);

        if (order == null)
        {
            return NotFound("Order not found or you do not have permission to view it.");
        }

        return View(order);
    }
}
