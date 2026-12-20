using KalsadaAlert.Data;
using KalsadaAlert.Models;
using KalsadaAlert.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Services
{
    public class HazardService(ApplicationDbContext context, NotificationService notificationService)
    {
        public void RecordStatusTransition(
            int hazardId,
            HazardStatus fromStatus,
            HazardStatus toStatus,
            string? changedById,
            string? note,
            DateTime? changedAt = null)
        {
            context.StatusHistories.Add(new StatusHistory
            {
                HazardId = hazardId,
                FromStatus = fromStatus,
                ToStatus = toStatus,
                ChangedById = changedById,
                Note = note,
                ChangedAt = changedAt ?? DateTime.UtcNow
            });
        }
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

            RecordStatusTransition(hazard.Id, HazardStatus.Reported, HazardStatus.Reported, reporterId, "Initial report submitted", now);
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

            RecordStatusTransition(hazard.Id, previousStatus, HazardStatus.Rejected, userId, "Withdrawn by reporter", now);

            await context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<HazardListViewModel> GetPagedHazardsAsync(
            HazardType? type = null,
            HazardSeverity? severity = null,
            HazardStatus? status = null,
            string? search = null,
            string sortBy = "newest",
            bool showUnverified = false,
            int page = 1,
            int pageSize = 10,
            bool onlyOverdue = false)
        {
            if (page < 1)
                page = 1;

            var nowUtc = DateTime.UtcNow;
            IQueryable<Hazard> query = context.Hazards.AsNoTracking().Where(h => h.Status != HazardStatus.Rejected);

            if (onlyOverdue)
            {
                query = query.Where(h =>
                    (h.Status == HazardStatus.Verified || h.Status == HazardStatus.Forwarded) &&
                    h.DueAt.HasValue &&
                    h.DueAt.Value < nowUtc);
            }
            else if (status.HasValue)
            {
                if (status.Value == HazardStatus.Reported && !showUnverified)
                {
                    query = query.Where(h => false);
                }
                else
                {
                    query = query.Where(h => h.Status == status.Value);
                }
            }
            else
            {
                // Default "Active" view: Verified + Forwarded (+ Reported if showUnverified is enabled), never Repaired
                query = showUnverified
                    ? query.Where(h => h.Status == HazardStatus.Verified || h.Status == HazardStatus.Forwarded || h.Status == HazardStatus.Reported)
                    : query.Where(h => h.Status == HazardStatus.Verified || h.Status == HazardStatus.Forwarded);
            }

            if (type.HasValue) query = query.Where(h => h.HazardType == type.Value);

            if (severity.HasValue) query = query.Where(h => h.Severity == severity.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(h =>
                    (h.LocationNote != null && h.LocationNote.ToLower().Contains(term)) || (h.Description != null && h.Description.ToLower().Contains(term)));
            }

            query = sortBy == "severity" ? query.OrderByDescending(h => h.Severity).ThenByDescending(h => h.CreatedAt) : query.OrderByDescending(h => h.CreatedAt);

            var totalCount = await query.CountAsync();

            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).Select(h => new HazardListItemViewModel
            {
                Id = h.Id,
                HazardType = h.HazardType,
                Severity = h.Severity,
                Status = h.Status,
                LocationNote = h.LocationNote,
                PhotoPath = h.PhotoPath,
                ConfirmationCount = h.ConfirmationCount,
                DueAt = h.DueAt,
                CreatedAt = h.CreatedAt
            }).ToListAsync();

            return new HazardListViewModel
            {
                SelectedType = type,
                SelectedSeverity = severity,
                SelectedStatus = status,
                SearchQuery = search,
                SortBy = sortBy,
                ShowUnverified = showUnverified,
                OnlyOverdue = onlyOverdue,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            };
        }

        public async Task<HazardDetailsViewModel?> GetHazardDetailsAsync(int id, string? currentUserId = null, bool isAdmin = false)
        {
            var hazard = await context.Hazards.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);

            if (hazard == null)
                return null;

            var isOwner = !string.IsNullOrEmpty(currentUserId) && hazard.ReporterId == currentUserId;

            if (hazard.Status == HazardStatus.Rejected && !isOwner && !isAdmin)
                return null;

            var hasConfirmed = !string.IsNullOrEmpty(currentUserId) && await context.Confirmations.AsNoTracking().AnyAsync(c => c.HazardId == id && c.UserId == currentUserId);

            var canConfirm = !string.IsNullOrEmpty(currentUserId) && !isOwner && !hasConfirmed && (hazard.Status == HazardStatus.Reported || hazard.Status == HazardStatus.Verified);

            var histories = await context.StatusHistories.AsNoTracking().Where(s => s.HazardId == id).OrderBy(s => s.ChangedAt).Select(s => new StatusHistoryItemViewModel
            {
                FromStatus = s.FromStatus,
                ToStatus = s.ToStatus,
                ChangedByDisplay = s.ChangedById == null ? "System (Auto-Verified)" : (s.ChangedById == hazard.ReporterId ? "Resident" : "Admin"),
                Note = s.Note,
                ChangedAt = s.ChangedAt
            }).ToListAsync();

            return new HazardDetailsViewModel
            {
                Id = hazard.Id,
                HazardType = hazard.HazardType,
                Severity = hazard.Severity,
                Status = hazard.Status,
                Latitude = hazard.Latitude,
                Longitude = hazard.Longitude,
                LocationNote = hazard.LocationNote,
                Description = hazard.Description,
                PhotoPath = hazard.PhotoPath,
                ConfirmationCount = hazard.ConfirmationCount,
                ResponsibleOffice = hazard.ResponsibleOffice,
                VerifiedAt = hazard.VerifiedAt,
                DueAt = hazard.DueAt,
                RepairedAt = hazard.RepairedAt,
                StaffNote = hazard.StaffNote,
                CreatedAt = hazard.CreatedAt,
                UpdatedAt = hazard.UpdatedAt,
                ReporterDisplay = "Reported by a resident",
                CanConfirm = canConfirm,
                HasConfirmed = hasConfirmed,
                IsOwner = isOwner,
                StatusHistory = histories
            };
        }

        public async Task<List<HazardListItemViewModel>> GetCitizenReportsAsync(string userId)
        {
            var hazard = await context.Hazards.AsNoTracking().Where(h => h.ReporterId == userId).OrderByDescending(h => h.CreatedAt).Select(h => new HazardListItemViewModel
            {
                Id = h.Id,
                HazardType = h.HazardType,
                Severity = h.Severity,
                Status = h.Status,
                LocationNote = h.LocationNote,
                PhotoPath = h.PhotoPath,
                ConfirmationCount = h.ConfirmationCount,
                DueAt = h.DueAt,
                CreatedAt = h.CreatedAt
            }).ToListAsync();

            return hazard;
        }

        public async Task<(Hazard Hazard, double DistanceMeters)?> FindNearbyDuplicateAsync(
            HazardType hazardType,
            double latitude,
            double longitude,
            double radiusMeters = 20)
        {
            var candidates = await context.Hazards
                .AsNoTracking()
                .Where(h => h.HazardType == hazardType &&
                            (h.Status == HazardStatus.Reported ||
                             h.Status == HazardStatus.Verified ||
                             h.Status == HazardStatus.Forwarded))
                .ToListAsync();

            Hazard? closestHazard = null;
            var closestDistance = double.MaxValue;

            foreach (var candidate in candidates)
            {
                var distance = GeoHelper.DistanceMeters(latitude, longitude, candidate.Latitude, candidate.Longitude);
                if (distance <= radiusMeters && distance < closestDistance)
                {
                    closestDistance = distance;
                    closestHazard = candidate;
                }
            }

            return closestHazard is null ? null : (closestHazard, closestDistance);
        }

        public async Task<List<HazardMapPinDto>> GetMapPinsAsync(bool showUnverified = false, bool includeRepaired = false)
        {
            IQueryable<Hazard> query = context.Hazards.AsNoTracking();

            if (includeRepaired)
            {
                query = query.Where(h => h.Status == HazardStatus.Repaired);
            }
            else if (showUnverified)
            {
                query = query.Where(h => h.Status == HazardStatus.Verified || h.Status == HazardStatus.Forwarded || h.Status == HazardStatus.Reported);
            }
            else
            {
                query = query.Where(h => h.Status == HazardStatus.Verified || h.Status == HazardStatus.Forwarded);
            }

            var hazard = await query.Select(h => new HazardMapPinDto
            {
                Id = h.Id,
                Latitude = h.Latitude,
                Longitude = h.Longitude,
                HazardType = h.HazardType.ToString(),
                Severity = h.Severity.ToString(),
                Status = h.Status.ToString(),
                PhotoPath = h.PhotoPath,
                LocationNote = h.LocationNote,
                Description = h.Description,
                ConfirmationCount = h.ConfirmationCount,
                DueAt = h.DueAt
            }).ToListAsync();

            return hazard;
        }

        public static int GetTargetRepairDays(HazardSeverity severity) => severity switch
        {
            HazardSeverity.Critical => 3,
            HazardSeverity.High => 7,
            HazardSeverity.Medium => 14,
            HazardSeverity.Low => 30,
            _ => 14
        };

        public async Task<(bool Success, bool AutoVerified, string? ErrorMessage)> ConfirmAsync(int hazardId, string userId)
        {
            var hazard = await context.Hazards.FindAsync(hazardId);
            if (hazard is null)
                return (false, false, "Hazard report not found.");

            if (hazard.ReporterId == userId)
                return (false, false, "You cannot confirm your own hazard report.");

            if (hazard.Status != HazardStatus.Reported && hazard.Status != HazardStatus.Verified)
                return (false, false, "Only Reported or Verified hazards can be confirmed.");

            var alreadyConfirmed = await context.Confirmations
                .AsNoTracking()
                .AnyAsync(c => c.HazardId == hazardId && c.UserId == userId);

            if (alreadyConfirmed)
                return (false, false, "You have already confirmed this hazard.");

            var now = DateTime.UtcNow;

            context.Confirmations.Add(new Confirmation
            {
                HazardId = hazardId,
                UserId = userId,
                CreatedAt = now
            });

            hazard.ConfirmationCount += 1;
            hazard.UpdatedAt = now;

            var autoVerified = false;
            if (hazard.Status == HazardStatus.Reported && hazard.ConfirmationCount >= 3)
            {
                hazard.Status = HazardStatus.Verified;
                hazard.VerifiedAt = now;
                hazard.DueAt = now.AddDays(GetTargetRepairDays(hazard.Severity));

                RecordStatusTransition(hazard.Id, HazardStatus.Reported, HazardStatus.Verified, null, "Auto-verified by community confirmations", now);

                autoVerified = true;
            }

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return (false, false, "You have already confirmed this hazard.");
            }

            if (autoVerified && hazard.Severity == HazardSeverity.Critical)
                await notificationService.DispatchCriticalHazardAlertsAsync(hazard);

            return (true, autoVerified, null);
        }

        public static readonly IReadOnlyList<string> AllowedResponsibleOffices =
        [
            "Barangay Hall",
            "City Engineering Office",
            "DPWH"
        ];

        public async Task<(bool Success, string? ErrorMessage)> ApproveHazardAsync(int hazardId, string adminUserId)
        {
            var hazard = await context.Hazards.FindAsync(hazardId);
            if (hazard is null)
                return (false, "Hazard report not found.");

            if (hazard.Status != HazardStatus.Reported)
                return (false, "Only Reported hazards can be approved.");

            var now = DateTime.UtcNow;
            hazard.Status = HazardStatus.Verified;
            hazard.VerifiedAt = now;
            hazard.DueAt = now.AddDays(GetTargetRepairDays(hazard.Severity));
            hazard.UpdatedAt = now;

            RecordStatusTransition(hazard.Id, HazardStatus.Reported, HazardStatus.Verified, adminUserId, "Approved by admin", now);
            await context.SaveChangesAsync();

            if (hazard.Severity == HazardSeverity.Critical)
                await notificationService.DispatchCriticalHazardAlertsAsync(hazard);

            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> RejectHazardAsync(int hazardId, string adminUserId, string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                return (false, "A rejection reason is required.");

            var hazard = await context.Hazards.FindAsync(hazardId);
            if (hazard is null)
                return (false, "Hazard report not found.");

            if (hazard.Status == HazardStatus.Repaired)
                return (false, "Cannot reject a hazard that has already been marked as Repaired.");

            if (hazard.Status == HazardStatus.Rejected)
                return (false, "Hazard report is already Rejected.");

            var now = DateTime.UtcNow;
            var previousStatus = hazard.Status;
            var trimmedReason = reason.Trim();

            hazard.Status = HazardStatus.Rejected;
            hazard.StaffNote = trimmedReason;
            hazard.UpdatedAt = now;

            RecordStatusTransition(hazard.Id, previousStatus, HazardStatus.Rejected, adminUserId, trimmedReason, now);
            await context.SaveChangesAsync();

            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> ForwardHazardAsync(int hazardId, string adminUserId, string? office, string? note = null)
        {
            var trimmedOffice = office?.Trim();
            var canonicalOffice = AllowedResponsibleOffices.FirstOrDefault(
                o => string.Equals(o, trimmedOffice, StringComparison.OrdinalIgnoreCase));

            if (canonicalOffice is null)
                return (false, "Responsible office must be Barangay Hall, City Engineering Office, or DPWH.");

            var hazard = await context.Hazards.FindAsync(hazardId);
            if (hazard is null)
                return (false, "Hazard report not found.");

            if (hazard.Status != HazardStatus.Verified && hazard.Status != HazardStatus.Forwarded)
                return (false, "Only Verified or Forwarded hazards can be forwarded to an office.");

            var now = DateTime.UtcNow;
            var previousStatus = hazard.Status;

            hazard.Status = HazardStatus.Forwarded;
            hazard.ResponsibleOffice = canonicalOffice;
            hazard.UpdatedAt = now;

            var trimmedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            if (trimmedNote is not null)
                hazard.StaffNote = trimmedNote;

            var historyNote = trimmedNote is null
                ? $"Forwarded to {canonicalOffice}"
                : $"Forwarded to {canonicalOffice}: {trimmedNote}";

            RecordStatusTransition(hazard.Id, previousStatus, HazardStatus.Forwarded, adminUserId, historyNote, now);
            await context.SaveChangesAsync();

            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> MarkRepairedAsync(int hazardId, string adminUserId, string? note = null)
        {
            var hazard = await context.Hazards.FindAsync(hazardId);
            if (hazard is null)
                return (false, "Hazard report not found.");

            if (hazard.Status != HazardStatus.Verified && hazard.Status != HazardStatus.Forwarded)
                return (false, "Only Verified or Forwarded hazards can be marked as Repaired.");

            var now = DateTime.UtcNow;
            var previousStatus = hazard.Status;
            var trimmedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

            hazard.Status = HazardStatus.Repaired;
            hazard.RepairedAt = now;
            hazard.UpdatedAt = now;

            if (trimmedNote is not null)
                hazard.StaffNote = trimmedNote;

            RecordStatusTransition(hazard.Id, previousStatus, HazardStatus.Repaired, adminUserId, trimmedNote ?? "Marked as repaired by admin", now);
            await context.SaveChangesAsync();

            return (true, null);
        }
    }
}
