using KalsadaAlert.Data;
using KalsadaAlert.Models;
using KalsadaAlert.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext context) : Controller
{
    [HttpGet]
    public IActionResult Index() => RedirectToAction(nameof(Dashboard));

    [HttpGet]
    public async Task<IActionResult> Dashboard(
        HazardStatus? status = null,
        HazardSeverity? severity = null,
        bool onlyOverdue = false)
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
}
