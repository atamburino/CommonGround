using Microsoft.AspNetCore.Mvc;
using csharp.Services;

namespace csharp.Controllers;

public class ClanController : Controller
{
    private readonly ILogger<ClanController> _logger;
    private readonly WiseOldManService _wiseOldManService;
    private const int CommonGroundGroupId = 8914;
    private const int RisingTideGroupId = 14713;

    public ClanController(ILogger<ClanController> logger, WiseOldManService wiseOldManService)
    {
        _logger = logger;
        _wiseOldManService = wiseOldManService;
    }

    public async Task<IActionResult> Leaderboard(int? groupId, string? period)
    {
        // Default to CommonGround if no groupId specified
        var targetGroupId = groupId ?? CommonGroundGroupId;

        // Fetch group details (always needed for group name/info)
        var group = await _wiseOldManService.GetGroupDetailsAsync(targetGroupId);

        if (group == null)
        {
            ViewBag.Error = "Failed to load clan data";
            return View();
        }

        // If period is specified, fetch records (gains) instead of total stats
        if (!string.IsNullOrWhiteSpace(period))
        {
            var records = await _wiseOldManService.GetGroupRecordsAsync(targetGroupId, period);
            if (records != null && records.Count > 0)
            {
                // Convert records to memberships format for display
                group.Memberships = records.Select(r => new Models.WiseOldMan.Membership
                {
                    PlayerId = r.PlayerId,
                    Role = "member",
                    Player = r.Player
                }).ToList();

                ViewBag.IsGainsView = true;
                ViewBag.Period = period;
            }
        }
        else
        {
            // Sort members by total XP (descending) for default view
            group.Memberships = group.Memberships
                .OrderByDescending(m => m.Player.Exp)
                .ToList();

            ViewBag.IsGainsView = false;
        }

        // Pass the current groupId and preset IDs to the view
        ViewBag.CurrentGroupId = targetGroupId;
        ViewBag.CommonGroundGroupId = CommonGroundGroupId;
        ViewBag.RisingTideGroupId = RisingTideGroupId;

        return View(group);
    }
}
