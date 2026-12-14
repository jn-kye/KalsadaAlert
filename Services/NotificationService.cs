using KalsadaAlert.Data;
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

            return (true, null);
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
    }
}