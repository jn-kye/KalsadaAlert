using KalsadaAlert.Data;
using KalsadaAlert.Models;
using KalsadaAlert.Services;
using KalsadaAlert.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(
    ApplicationDbContext context,
    HazardService hazardService,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public IActionResult Index() => RedirectToAction(nameof(Dashboard));

    [HttpGet]
    public async Task<IActionResult> Dashboard(
        HazardStatus? status = null,
        HazardSeverity? severity = null,
        bool onlyOverdue = false,
        string? search = null)
    {
        var now = DateTime.UtcNow;

        var totalReported = await context.Hazards
            .CountAsync(h => h.Status == HazardStatus.Reported);

        var totalVerified = await context.Hazards
            .CountAsync(h => h.Status == HazardStatus.Verified);

        var totalForwarded = await context.Hazards
            .CountAsync(h => h.Status == HazardStatus.Forwarded);

        var totalOverdue = await context.Hazards
            .CountAsync(h =>
                (h.Status == HazardStatus.Verified || h.Status == HazardStatus.Forwarded)
                && h.DueAt != null
                && h.DueAt < now);

        var totalRepaired = await context.Hazards
            .CountAsync(h => h.Status == HazardStatus.Repaired);

        IQueryable<Hazard> query = context.Hazards.AsNoTracking();

        if (status.HasValue)
            query = query.Where(h => h.Status == status.Value);

        if (severity.HasValue)
            query = query.Where(h => h.Severity == severity.Value);

        if (onlyOverdue)
        {
            query = query.Where(h =>
                (h.Status == HazardStatus.Verified || h.Status == HazardStatus.Forwarded)
                && h.DueAt != null
                && h.DueAt < now);
        }

        var trimmedSearch = search?.Trim();
        if (!string.IsNullOrWhiteSpace(trimmedSearch))
        {
            var term = trimmedSearch.ToLower();
            var parsedId = int.TryParse(term.TrimStart('#'), out var idVal) ? idVal : (int?)null;
            var matchingTypes = Enum.GetValues<HazardType>()
                .Where(t =>
                    t.ToString().ToLower().Contains(term) ||
                    KalsadaAlert.Helpers.HazardDisplayHelper.FormatHazardType(t).ToLower().Contains(term))
                .ToList();

            query = query.Where(h =>
                (parsedId.HasValue && h.Id == parsedId.Value) ||
                matchingTypes.Contains(h.HazardType) ||
                (h.LocationNote != null && h.LocationNote.ToLower().Contains(term)) ||
                (h.Description != null && h.Description.ToLower().Contains(term)) ||
                (h.ResponsibleOffice != null && h.ResponsibleOffice.ToLower().Contains(term)) ||
                (h.StaffNote != null && h.StaffNote.ToLower().Contains(term)));
        }

        var hazards = await query
            .OrderByDescending(h => h.Severity)
            .ThenByDescending(h => h.CreatedAt)
            .Select(h => new AdminHazardItemViewModel
            {
                Id = h.Id,
                HazardType = h.HazardType,
                Severity = h.Severity,
                Status = h.Status,
                LocationNote = h.LocationNote,
                ConfirmationCount = h.ConfirmationCount,
                ResponsibleOffice = h.ResponsibleOffice,
                StaffNote = h.StaffNote,
                VerifiedAt = h.VerifiedAt,
                DueAt = h.DueAt,
                RepairedAt = h.RepairedAt,
                CreatedAt = h.CreatedAt
            })
            .ToListAsync();

        var model = new AdminDashboardViewModel
        {
            TotalReported = totalReported,
            TotalVerified = totalVerified,
            TotalForwarded = totalForwarded,
            TotalOverdue = totalOverdue,
            TotalRepaired = totalRepaired,
            SelectedStatus = status,
            SelectedSeverity = severity,
            OnlyOverdue = onlyOverdue,
            SearchQuery = trimmedSearch,
            Hazards = hazards
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Notifications()
    {
        var logs = await context.AlertNotifications
            .AsNoTracking()
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new AdminNotificationLogItemViewModel
            {
                Id = n.Id,
                HazardId = n.HazardId,
                HazardType = n.Hazard != null ? n.Hazard.HazardType : HazardType.OpenManhole,
                LocationNote = n.Hazard != null ? n.Hazard.LocationNote : null,
                RecipientDisplay = n.User != null && !string.IsNullOrWhiteSpace(n.User.DisplayName)
                    ? n.User.DisplayName
                    : "Resident",
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();

        return View(logs);
    }

    [HttpGet]
    public async Task<IActionResult> OpenNotification(int id)
    {
        var notification = await context.AlertNotifications.FindAsync(id);
        if (notification is null)
            return RedirectToAction(nameof(Notifications));

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await context.SaveChangesAsync();
        }

        return RedirectToAction("Details", "Hazards", new { id = notification.HazardId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var adminUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(adminUserId))
            return Challenge();

        var (success, errorMessage) = await hazardService.ApproveHazardAsync(id, adminUserId);
        if (success)
            TempData["SuccessMessage"] = $"Hazard #{id} approved and marked as Verified.";
        else
            TempData["ErrorMessage"] = errorMessage ?? "Unable to approve hazard.";

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? reason)
    {
        var adminUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(adminUserId))
            return Challenge();

        var (success, errorMessage) = await hazardService.RejectHazardAsync(id, adminUserId, reason);
        if (success)
            TempData["SuccessMessage"] = $"Hazard #{id} rejected.";
        else
            TempData["ErrorMessage"] = errorMessage ?? "Unable to reject hazard.";

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Forward(int id, string? office, string? note = null)
    {
        var adminUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(adminUserId))
            return Challenge();

        var (success, errorMessage) = await hazardService.ForwardHazardAsync(id, adminUserId, office, note);
        if (success)
            TempData["SuccessMessage"] = $"Hazard #{id} forwarded to {office?.Trim()}.";
        else
            TempData["ErrorMessage"] = errorMessage ?? "Unable to forward hazard.";

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRepaired(int id, string? note = null)
    {
        var adminUserId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(adminUserId))
            return Challenge();

        var (success, errorMessage) = await hazardService.MarkRepairedAsync(id, adminUserId, note);
        if (success)
            TempData["SuccessMessage"] = $"Hazard #{id} marked as Repaired.";
        else
            TempData["ErrorMessage"] = errorMessage ?? "Unable to mark hazard as repaired.";

        return RedirectToAction(nameof(Dashboard));
    }
}
