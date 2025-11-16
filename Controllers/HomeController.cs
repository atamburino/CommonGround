using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using csharp.Models;
using csharp.Services;

namespace csharp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly WiseOldManService _wiseOldManService;

    public HomeController(ILogger<HomeController> logger, WiseOldManService wiseOldManService)
    {
        _logger = logger;
        _wiseOldManService = wiseOldManService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> PlayerStats(string? username)
    {
        // If no username provided, just show the search form
        if (string.IsNullOrWhiteSpace(username))
        {
            return View();
        }

        var player = await _wiseOldManService.GetPlayerStatsAsync(username);

        if (player == null)
        {
            ViewBag.Error = $"Could not find player: {username}";
            return View();
        }

        return View(player);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
