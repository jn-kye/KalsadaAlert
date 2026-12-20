using KalsadaAlert.Models;
using KalsadaAlert.Services;
using KalsadaAlert.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KalsadaAlert.Controllers
{
    [Authorize]
    public class AlertsController(
        NotificationService notificationService,
        UserManager<ApplicationUser> userManager) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var subscriptions = await notificationService.GetUserSubscriptionsAsync(userId);
            var notifications = await notificationService.GetUserNotificationsAsync(userId);

            return View(new AlertsIndexViewModel
            {
                Subscriptions = subscriptions,
                Notifications = notifications
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePin([Bind(Prefix = "NewPin")] AlertSubscriptionViewModel model)
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                var subscriptions = await notificationService.GetUserSubscriptionsAsync(userId);
                var notifications = await notificationService.GetUserNotificationsAsync(userId);
                return View("Index", new AlertsIndexViewModel
                {
                    NewPin = model,
                    Subscriptions = subscriptions,
                    Notifications = notifications
                });
            }

            var (success, errorMessage) = await notificationService.SaveSubscriptionAsync(model, userId);
            if (success)
                TempData["SuccessMessage"] = $"Alert area '{model.Label.Trim()}' saved.";
            else
                TempData["ErrorMessage"] = errorMessage ?? "Unable to save alert area.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePin(int id)
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var (success, errorMessage) = await notificationService.DeleteSubscriptionAsync(id, userId);
            if (success)
                TempData["SuccessMessage"] = "Alert area removed.";
            else
                TempData["ErrorMessage"] = errorMessage ?? "Unable to remove alert area.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var (success, errorMessage) = await notificationService.MarkAsReadAsync(id, userId);
            if (!success)
                TempData["ErrorMessage"] = errorMessage ?? "Unable to mark notification as read.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Open(int id)
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var notifications = await notificationService.GetUserNotificationsAsync(userId);
            var target = notifications.FirstOrDefault(n => n.Id == id);
            if (target is null)
                return RedirectToAction(nameof(Index));

            if (!target.IsRead)
            {
                await notificationService.MarkAsReadAsync(id, userId);
            }

            return RedirectToAction("Details", "Hazards", new { id = target.HazardId });
        }

        [HttpGet]
        public async Task<IActionResult> UnreadCount()
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var count = await notificationService.GetUnreadCountAsync(userId);
            return Json(new { count });
        }

        [HttpGet]
        public async Task<IActionResult> LatestUnread()
        {
            var userId = userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var notifications = await notificationService.GetUserNotificationsAsync(userId);
            var latest = notifications.FirstOrDefault(n => !n.IsRead);
            if (latest is null)
                return Json(new { hasAlert = false });

            return Json(new
            {
                hasAlert = true,
                id = latest.Id,
                hazardId = latest.HazardId,
                message = latest.Message
            });
        }
    }
}
