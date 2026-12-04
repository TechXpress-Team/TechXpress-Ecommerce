using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechXpress.Data.Constants;
using TechXpress.Data.Entities;
using TechXpress.Services.Interfaces;
using TechXpress.Web.Models.Support;

namespace TechXpress.Web.Controllers;

/// <summary>
/// Controller for customer support, contact forms, visitor login assistance, and community feedback.
/// </summary>
public class SupportController : Controller
{
    private readonly ISupportService _supportService;
    private readonly UserManager<ApplicationUser> _userManager;

    public SupportController(ISupportService supportService, UserManager<ApplicationUser> userManager)
    {
        _supportService = supportService;
        _userManager = userManager;
    }

    // GET: /Support/Contact
    [HttpGet]
    public async Task<IActionResult> Contact()
    {
        var model = new ContactViewModel();
        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                model.Name = user.FullName;
                model.Email = user.Email ?? string.Empty;
            }
        }

        return View(model);
    }

    // POST: /Support/Contact
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        string? userId = null;
        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            userId = user?.Id;
        }

        var message = new ContactMessage
        {
            UserId = userId,
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            MessageType = model.MessageType,
            Subject = model.Subject.Trim(),
            MessageBody = model.MessageBody.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var (success, responseMsg) = await _supportService.SubmitContactMessageAsync(message);
        TempData["Success"] = responseMsg;

        return RedirectToAction("Index", "Home");
    }

    // GET: /Support/Help (Visitor Login Support)
    [HttpGet]
    public IActionResult Help()
    {
        var model = new ContactViewModel
        {
            MessageType = AppConstants.MessageTypes.LoginSupport,
            Subject = "Account Login Assistance"
        };
        return View(model);
    }

    // POST: /Support/Help
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Help(ContactViewModel model)
    {
        model.MessageType = AppConstants.MessageTypes.LoginSupport;
        if (!ModelState.IsValid)
            return View(model);

        var message = new ContactMessage
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            MessageType = AppConstants.MessageTypes.LoginSupport,
            Subject = model.Subject.Trim(),
            MessageBody = model.MessageBody.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var (success, responseMsg) = await _supportService.SubmitContactMessageAsync(message);
        TempData["Success"] = "Support request received. A representative will contact you via email.";

        return RedirectToAction("Login", "Account");
    }

    // GET: /Support/Feedback
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Feedback()
    {
        var allFeedbacks = await _supportService.GetAllFeedbacksAsync();
        var model = new FeedbackViewModel
        {
            RecentFeedbacks = allFeedbacks.OrderByDescending(f => f.CreatedAt).Take(10).ToList()
        };

        return View(model);
    }

    // POST: /Support/Feedback
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Feedback(FeedbackViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (!ModelState.IsValid)
        {
            var all = await _supportService.GetAllFeedbacksAsync();
            model.RecentFeedbacks = all.OrderByDescending(f => f.CreatedAt).Take(10).ToList();
            return View(model);
        }

        var feedback = new Feedback
        {
            UserId = user.Id,
            Rating = model.Rating,
            FeedbackType = model.FeedbackType,
            Comment = model.Comment?.Trim(),
            Suggestion = model.Suggestion?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var (success, responseMsg) = await _supportService.SubmitFeedbackAsync(feedback);

        if (success)
        {
            TempData["Success"] = responseMsg;
            return RedirectToAction(nameof(Feedback));
        }

        TempData["Error"] = responseMsg;
        var list = await _supportService.GetAllFeedbacksAsync();
        model.RecentFeedbacks = list.OrderByDescending(f => f.CreatedAt).Take(10).ToList();
        return View(model);
    }
}
