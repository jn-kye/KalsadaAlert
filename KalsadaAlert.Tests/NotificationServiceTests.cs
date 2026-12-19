using KalsadaAlert.Data;
using KalsadaAlert.Models;
using KalsadaAlert.Services;
using KalsadaAlert.ViewModels;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Tests
{
    [TestFixture]
    public class NotificationServiceTests
    {
        private ApplicationDbContext _context = null!;
        private SqliteConnection _connection = null!;
        private NotificationService _service = null!;

        [SetUp]
        public async Task SetUp()
        {
            (_context, _connection) = TestDbFactory.CreateContext();
            _service = new NotificationService(_context);

            await TestDbFactory.SeedUserAsync(_context, "user-1", "citizen1@test.local", "Citizen One");
            await TestDbFactory.SeedUserAsync(_context, "user-2", "citizen2@test.local", "Citizen Two");
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
            _connection.Dispose();
        }

        [Test]
        public async Task SaveSubscriptionAsync_FourthPinForSameUser_ReturnsLimitError()
        {
            // Arrange
            for (var i = 1; i <= 3; i++)
            {
                var pin = new AlertSubscriptionViewModel
                {
                    Label = $"Area {i}",
                    Latitude = 14.5979 + (i * 0.001),
                    Longitude = 121.0108,
                    RadiusMeters = 500
                };
                var saved = await _service.SaveSubscriptionAsync(pin, "user-1");
                Assert.That(saved.Success, Is.True);
            }

            var fourthPin = new AlertSubscriptionViewModel
            {
                Label = "Area 4",
                Latitude = 14.602,
                Longitude = 121.0108,
                RadiusMeters = 500
            };

            // Act
            var fourthResult = await _service.SaveSubscriptionAsync(fourthPin, "user-1");

            // Assert
            Assert.That(fourthResult.Success, Is.False);
            Assert.That(fourthResult.ErrorMessage, Is.EqualTo("Alert area limit reached"));
        }

        [Test]
        public async Task DeleteSubscriptionAsync_DifferentUser_ReturnsFailure()
        {
            // Arrange
            await _service.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "Home",
                Latitude = 14.5979,
                Longitude = 121.0108,
                RadiusMeters = 300
            }, "user-1");
            var sub = await _context.AlertSubscriptions.SingleAsync(s => s.UserId == "user-1");

            // Act
            var result = await _service.DeleteSubscriptionAsync(sub.Id, "user-2");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Is.EqualTo("Action not allowed"));
        }

        [Test]
        public async Task DispatchCriticalHazardAlertsAsync_NonCriticalHazard_CreatesZeroNotifications()
        {
            // Arrange
            await _service.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "PUP",
                Latitude = 14.5979,
                Longitude = 121.0108,
                RadiusMeters = 500
            }, "user-2");

            var highHazard = await SeedHazardAsync(HazardSeverity.High, 14.5980, 121.0108, "user-1");

            // Act
            var created = await _service.DispatchCriticalHazardAlertsAsync(highHazard);

            // Assert
            Assert.That(created, Is.EqualTo(0));
            Assert.That(await _context.AlertNotifications.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task DispatchCriticalHazardAlertsAsync_OverlappingPinsWithinRadius_CreatesOneNotificationUsingClosestDistanceAndExcludesReporter()
        {
            // Arrange
            await _service.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "Reporter Pin",
                Latitude = 14.5979,
                Longitude = 121.0108,
                RadiusMeters = 500
            }, "user-1");
            await _service.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "Farther Pin",
                Latitude = 14.5990,
                Longitude = 121.0108,
                RadiusMeters = 500
            }, "user-2");
            await _service.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "Closer Pin",
                Latitude = 14.5980,
                Longitude = 121.0108,
                RadiusMeters = 500
            }, "user-2");

            var criticalHazard = await SeedHazardAsync(HazardSeverity.Critical, 14.5980, 121.0108, "user-1");

            // Act
            var created = await _service.DispatchCriticalHazardAlertsAsync(criticalHazard);

            // Assert
            Assert.That(created, Is.EqualTo(1));
            var notification = await _context.AlertNotifications.SingleAsync();
            Assert.That(notification.UserId, Is.EqualTo("user-2"));
            Assert.That(notification.Message, Does.Contain("within 0m: Open Manhole"));
        }

        [Test]
        public async Task DispatchCriticalHazardAlertsAsync_CriticalOutsideRadius_CreatesZeroNotifications()
        {
            // Arrange
            await _service.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "PUP Gate",
                Latitude = 14.5979,
                Longitude = 121.0108,
                RadiusMeters = 100
            }, "user-2");

            var farCriticalHazard = await SeedHazardAsync(HazardSeverity.Critical, 14.6100, 121.0108, "user-1");

            // Act
            var created = await _service.DispatchCriticalHazardAlertsAsync(farCriticalHazard);

            // Assert
            Assert.That(created, Is.EqualTo(0));
            Assert.That(await _context.AlertNotifications.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task MarkAsReadAsync_UnreadNotification_MarksReadAndDecrementsUnreadCount()
        {
            // Arrange
            await _service.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "PUP Gate",
                Latitude = 14.5980,
                Longitude = 121.0108,
                RadiusMeters = 500
            }, "user-2");
            var criticalHazard = await SeedHazardAsync(HazardSeverity.Critical, 14.5981, 121.0108, "user-1");
            await _service.DispatchCriticalHazardAlertsAsync(criticalHazard);
            var notification = await _context.AlertNotifications.SingleAsync(n => n.UserId == "user-2");

            // Act
            var unreadBefore = await _service.GetUnreadCountAsync("user-2");
            var markResult = await _service.MarkAsReadAsync(notification.Id, "user-2");
            var unreadAfter = await _service.GetUnreadCountAsync("user-2");

            // Assert
            Assert.That(unreadBefore, Is.EqualTo(1));
            Assert.That(markResult.Success, Is.True);
            Assert.That(unreadAfter, Is.EqualTo(0));
        }

        private async Task<Hazard> SeedHazardAsync(HazardSeverity severity, double latitude, double longitude, string reporterId)
        {
            var hazard = new Hazard
            {
                HazardType = HazardType.OpenManhole,
                Severity = severity,
                Status = HazardStatus.Verified,
                Latitude = latitude,
                Longitude = longitude,
                PhotoPath = "/uploads/sample.jpg",
                ReporterId = reporterId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Hazards.Add(hazard);
            await _context.SaveChangesAsync();
            return hazard;
        }
    }
}
