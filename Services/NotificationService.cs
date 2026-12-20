using KalsadaAlert.Data;
using KalsadaAlert.Helpers;
using KalsadaAlert.Models;
using KalsadaAlert.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Services
{
    public class NotificationService(ApplicationDbContext context)
    {
        public const int MaxSubscriptionsPerUser = 3;
        public async Task<List<AlertSubscription>> GetUserSubscriptionsAsync(string userId)
        {
            return await context.AlertSubscriptions.AsNoTracking().Where(s => s.UserId == userId).OrderByDescending(s => s.CreatedAt).ToListAsync();
        }

        public async Task<(bool Success, string? ErrorMessage)> SaveSubscriptionAsync(AlertSubscriptionViewModel model, string userId)
        {
            var currentCount = await context.AlertSubscriptions.CountAsync(s => s.UserId == userId);

            if (currentCount >= MaxSubscriptionsPerUser)
                return (false, "Alert area limit reached");

            var subscription = new AlertSubscription
            {
                UserId = userId,
                Label = model.Label.Trim(),
                Latitude = model.Latitude!.Value,
                Longitude = model.Longitude!.Value,
                RadiusMeters = model.RadiusMeters,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
            };

            context.AlertSubscriptions.Add(subscription);
            await context.SaveChangesAsync();

            await DispatchExistingCriticalHazardsForSubscriptionAsync(subscription);

            return (true, null);
        }

        private async Task DispatchExistingCriticalHazardsForSubscriptionAsync(AlertSubscription subscription)
        {
            var activeCriticalHazards = await context.Hazards
                .AsNoTracking()
                .Where(h =>
                    h.Severity == HazardSeverity.Critical &&
                    (h.Status == HazardStatus.Verified || h.Status == HazardStatus.Forwarded) &&
                    h.ReporterId != subscription.UserId)
                .ToListAsync();

            if (activeCriticalHazards.Count == 0)
                return;

            var existingHazardIds = (await context.AlertNotifications
                .AsNoTracking()
                .Where(n => n.UserId == subscription.UserId)
                .Select(n => n.HazardId)
                .ToListAsync())
                .ToHashSet();

            var now = DateTime.UtcNow;
            var added = 0;

            foreach (var hazard in activeCriticalHazards)
            {
                if (existingHazardIds.Contains(hazard.Id))
                    continue;

                var distance = GeoHelper.DistanceMeters(hazard.Latitude, hazard.Longitude, subscription.Latitude, subscription.Longitude);
                if (distance <= subscription.RadiusMeters)
                {
                    var roundedMeters = (int)Math.Round(distance);
                    var typeLabel = HazardDisplayHelper.FormatHazardType(hazard.HazardType);
                    context.AlertNotifications.Add(new AlertNotification
                    {
                        HazardId = hazard.Id,
                        UserId = subscription.UserId,
                        Message = $"Critical Hazard Verified within {roundedMeters}m: {typeLabel}",
                        IsRead = false,
                        CreatedAt = now
                    });
                    added++;
                }
            }

            if (added == 0)
                return;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
            }
        }

        public async Task<(bool Success, string? ErrorMessage)>DeleteSubscriptionAsync(int id, string userId)
        {
            var sub = await context.AlertSubscriptions.FindAsync(id);
            if (sub == null)
                return (false, "Alert area not found");

            if (sub.UserId != userId)
                return (false, "Action not allowed");

            context.AlertSubscriptions.Remove(sub);
            await context.SaveChangesAsync();

            return (true, null);
        }

        public async Task<List<AlertNotification>> GetUserNotificationsAsync(string userId)
        {
            return await context.AlertNotifications
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await context.AlertNotifications.CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task<(bool Success, string? ErrorMessage)>MarkAsReadAsync(int notificationId, string userId)
        {
            var notification = await context.AlertNotifications.FindAsync(notificationId);

            if (notification == null)
                return (false, "Notification not found");

            if (notification.UserId != userId)
                return (false, "Action not allowed");
            
            if (!notification.IsRead)
            {
                notification.IsRead = true;
                await context.SaveChangesAsync();
            }

            return (true, null);
        }

        public async Task<int> DispatchCriticalHazardAlertsAsync(Hazard hazard)
        {
            if (hazard.Severity != HazardSeverity.Critical)
                return 0;

            var activeSubscriptions = await context.AlertSubscriptions
                .AsNoTracking()
                .Where(s => s.IsActive && s.UserId != hazard.ReporterId)
                .ToListAsync();

            if (activeSubscriptions.Count == 0)
                return 0;

            var closestMatchByUser = new Dictionary<string, double>();
            foreach (var sub in activeSubscriptions)
            {
                var distance = GeoHelper.DistanceMeters(hazard.Latitude, hazard.Longitude, sub.Latitude, sub.Longitude);
                if (distance <= sub.RadiusMeters)
                {
                    if (!closestMatchByUser.TryGetValue(sub.UserId, out var existingDistance) || distance < existingDistance)
                        closestMatchByUser[sub.UserId] = distance;
                }
            }

            if (closestMatchByUser.Count == 0)
                return 0;

            var existingUserIds = (await context.AlertNotifications
                .AsNoTracking()
                .Where(n => n.HazardId == hazard.Id)
                .Select(n => n.UserId)
                .ToListAsync())
                .ToHashSet();

            var now = DateTime.UtcNow;
            var typeLabel = HazardDisplayHelper.FormatHazardType(hazard.HazardType);
            var createdCount = 0;

            foreach (var (userId, distance) in closestMatchByUser)
            {
                if (existingUserIds.Contains(userId))
                    continue;

                var roundedMeters = (int)Math.Round(distance);
                context.AlertNotifications.Add(new AlertNotification
                {
                    HazardId = hazard.Id,
                    UserId = userId,
                    Message = $"Critical Hazard Verified within {roundedMeters}m: {typeLabel}",
                    IsRead = false,
                    CreatedAt = now
                });
                createdCount++;
            }

            if (createdCount == 0)
                return 0;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return 0;
            }

            return createdCount;
        }
    }
}