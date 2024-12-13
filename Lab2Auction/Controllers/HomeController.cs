// HomeController.cs
using System.Diagnostics;
using Lab2Auction.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Lab2Auction.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Lab2Auction.Controllers;
// Controller to handle home page related actions. Requires user authorization.
[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly UserManager<AccountUser> _userManager;

    // Constructor to inject logger and user manager services
    public HomeController(ILogger<HomeController> logger, UserManager<AccountUser> userManager)
    {
        _logger = logger;
        _userManager = userManager;
    }

    // Displays the Index page and passes the current user's username to the view
    public IActionResult Index()
    {
        ViewData["UserName"] = _userManager.GetUserAsync(User).Result.UserName;
        return View();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewVM { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}