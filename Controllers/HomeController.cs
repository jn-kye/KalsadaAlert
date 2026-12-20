using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KalsadaAlert.Models;
using KalsadaAlert.Services;

namespace KalsadaAlert.Controllers;

public class HomeController(HazardService hazardService) : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> List(
        HazardType? type = null,
        HazardType? selectedType = null,
        HazardSeverity? severity = null,
        HazardSeverity? selectedSeverity = null,
        string? status = null,
        HazardStatus? selectedStatus = null,
        string? search = null,
        string? searchQuery = null,
        string sortBy = "newest",
        bool showUnverified = false,
        bool onlyOverdue = false,
        int page = 1,
        int? currentPage = null)
    {
        HazardStatus? resolvedStatus = selectedStatus;
        bool resolvedOnlyOverdue = onlyOverdue;

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (string.Equals(status, "Overdue", StringComparison.OrdinalIgnoreCase))
            {
                resolvedOnlyOverdue = true;
                resolvedStatus = null;
            }
            else if (string.Equals(status, "Unverified", StringComparison.OrdinalIgnoreCase))
            {
                resolvedStatus = HazardStatus.Reported;
                resolvedOnlyOverdue = false;
            }
            else if (Enum.TryParse<HazardStatus>(status, ignoreCase: true, out var parsedStatus))
            {
                resolvedStatus = parsedStatus;
                resolvedOnlyOverdue = false;
            }
        }

        var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
        var includeUnverified = isAuthenticated && (showUnverified || resolvedStatus == HazardStatus.Reported || (!resolvedStatus.HasValue && !resolvedOnlyOverdue));

        var model = await hazardService.GetPagedHazardsAsync(
            type: type ?? selectedType,
            severity: severity ?? selectedSeverity,
            status: resolvedStatus,
            search: search ?? searchQuery,
            sortBy: sortBy,
            showUnverified: includeUnverified,
            page: currentPage ?? page,
            onlyOverdue: resolvedOnlyOverdue);

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> MapPins(bool showUnverified = false, bool includeRepaired = false)
    {
        var includeUnverified = showUnverified && (User.Identity?.IsAuthenticated ?? false);

        var pins = await hazardService.GetMapPinsAsync(includeUnverified, includeRepaired);

        return Json(pins);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
