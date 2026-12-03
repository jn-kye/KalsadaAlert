using KalsadaAlert.Data;
using KalsadaAlert.Models;
using KalsadaAlert.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Services
{
    public class HazardService(ApplicationDbContext context)
    {
        public async Task<Hazard> CreateHazardAsync(HazardCreateViewModel model, string photoPath, string reporterId)
        {
            var now = DateTime.UtcNow;
            var hazard = new Hazard
            {
                HazardType = model.HazardType,
                Severity = model.Severity,
                Latitude = model.Latitude!.Value,
                Longitude = model.Longitude!.Value,
                LocationNote = string.IsNullOrWhiteSpace(model.LocationNote) ? null : model.LocationNote.Trim(),
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                PhotoPath = photoPath,
                Status = HazardStatus.Reported,
                ReporterId = reporterId,
                ConfirmationCount = 0,
                CreatedAt = now,
                UpdatedAt = now
            };

            context.Hazards.Add(hazard);
            await context.SaveChangesAsync();

            var history = new StatusHistory
            {
                HazardId = hazard.Id,
                FromStatus = HazardStatus.Reported,
                ToStatus = HazardStatus.Reported,
                ChangedById = reporterId,
                Note = "Initial report submitted",
                ChangedAt = now
            };

            context.StatusHistories.Add(history);
            await context.SaveChangesAsync();

            return hazard;
        }

        public async Task<(bool Success, string? ErrorMessage)> WithdrawHazardAsync(int hazardId, string userId)
        {
            var hazard = await context.Hazards.FindAsync(hazardId);
            if (hazard == null)
                return (false, "Hazard report not found.");
            if (hazard.ReporterId != userId)
                return (false, "You can only withdraw your own reports");
            if (hazard.Status != HazardStatus.Reported || hazard.ConfirmationCount > 0)
                return (false, "Only unverified reports with 0 confirmations can be withdrawn");

            var now = DateTime.UtcNow;
            var previousStatus = hazard.Status;

            hazard.Status = HazardStatus.Rejected;
            hazard.StaffNote = "Withdrawn by reporter";
            hazard.UpdatedAt = now;

            context.StatusHistories.Add(new StatusHistory
            {
                HazardId = hazard.Id,
                FromStatus = previousStatus,
                ToStatus = HazardStatus.Rejected,
                ChangedById = userId,
                Note = "Withdrawn by reporter",
                ChangedAt = now
            });

            await context.SaveChangesAsync();
            return (true, null);
        }
    }
}
