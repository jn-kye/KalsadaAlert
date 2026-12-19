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
        HazardStatus? status = null,
        HazardStatus? selectedStatus = null,
        string? search = null,
        string? searchQuery = null,
        string sortBy = "newest",
        bool showUnverified = false,
        bool onlyOverdue = false,
        int page = 1,
        int? currentPage = null)
    {
        var resolvedStatus = status ?? selectedStatus;
        var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
        var includeUnverified = isAuthenticated && (showUnverified || resolvedStatus == HazardStatus.Reported);

        var model = await hazardService.GetPagedHazardsAsync(
            type: type ?? selectedType,
            severity: severity ?? selectedSeverity,
            status: resolvedStatus,
            search: search ?? searchQuery,
            sortBy: sortBy,
            showUnverified: includeUnverified,
            page: currentPage ?? page,
            onlyOverdue: onlyOverdue);

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> MapPins(bool showUnverified = false)
    {
        var includeUnverified = showUnverified && (User.Identity?.IsAuthenticated ?? false);

        var pins = await hazardService.GetMapPinsAsync(includeUnverified);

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
