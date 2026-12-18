using KalsadaAlert.Data;
using KalsadaAlert.Models;
using KalsadaAlert.Services;
using KalsadaAlert.ViewModels;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Tests
{
    [TestFixture]
    public class HazardServiceTests
    {
        private ApplicationDbContext _context = null!;
        private SqliteConnection _connection = null!;
        private NotificationService _notificationService = null!;
        private HazardService _hazardService = null!;

        [SetUp]
        public async Task SetUp()
        {
            (_context, _connection) = TestDbFactory.CreateContext();
            _notificationService = new NotificationService(_context);
            _hazardService = new HazardService(_context, _notificationService);

            await TestDbFactory.SeedUserAsync(_context, "user-1", "citizen1@test.local", "Citizen One");
            await TestDbFactory.SeedUserAsync(_context, "user-2", "citizen2@test.local", "Citizen Two");
            await TestDbFactory.SeedUserAsync(_context, "user-3", "citizen3@test.local", "Citizen Three");
            await TestDbFactory.SeedUserAsync(_context, "admin-1", "admin@test.local", "Admin");
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
            _connection.Dispose();
        }

        [Test]
        public async Task CreateHazardAsync_ValidModel_CreatesReportedHazardAndInitialHistory()
        {
            // Arrange
            var model = new HazardCreateViewModel
            {
                HazardType = HazardType.OpenManhole,
                Severity = HazardSeverity.Critical,
                Latitude = 14.5979,
                Longitude = 121.0108,
                LocationNote = "  PUP Main Gate  ",
                Description = "  Uncovered manhole  "
            };

            // Act
            var hazard = await _hazardService.CreateHazardAsync(model, "/uploads/photo.jpg", "user-1");

            // Assert
            Assert.That(hazard.Id, Is.GreaterThan(0));
            Assert.That(hazard.Status, Is.EqualTo(HazardStatus.Reported));
            Assert.That(hazard.ConfirmationCount, Is.EqualTo(0));
            Assert.That(hazard.LocationNote, Is.EqualTo("PUP Main Gate"));

            var history = await _context.StatusHistories.SingleAsync(s => s.HazardId == hazard.Id);
            Assert.That(history.FromStatus, Is.EqualTo(HazardStatus.Reported));
            Assert.That(history.ToStatus, Is.EqualTo(HazardStatus.Reported));
            Assert.That(history.ChangedById, Is.EqualTo("user-1"));
        }

        [Test]
        public async Task FindNearbyDuplicateAsync_SameTypeWithin20m_ReturnsClosestOpenHazard()
        {
            // Arrange
            var farther = await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.Medium, HazardStatus.Verified, 14.59695, 121.0115);
            var closer = await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.High, HazardStatus.Reported, 14.59685, 121.0115);

            // Act
            var match = await _hazardService.FindNearbyDuplicateAsync(HazardType.DeepPothole, 14.59680, 121.0115);

            // Assert
            Assert.That(match, Is.Not.Null);
            Assert.That(match!.Value.Hazard.Id, Is.EqualTo(closer.Id));
            Assert.That(match.Value.Hazard.Id, Is.Not.EqualTo(farther.Id));
            Assert.That(match.Value.DistanceMeters, Is.LessThan(20.0));
        }

        [Test]
        public async Task FindNearbyDuplicateAsync_DifferentTypeAtSameLocation_ReturnsNull()
        {
            // Arrange
            await SeedHazardAsync(HazardType.OpenManhole, HazardSeverity.Critical, HazardStatus.Verified, 14.5979, 121.0108);

            // Act
            var match = await _hazardService.FindNearbyDuplicateAsync(HazardType.BrokenSidewalk, 14.5979, 121.0108);

            // Assert
            Assert.That(match, Is.Null);
        }

        [Test]
        public async Task FindNearbyDuplicateAsync_RejectedOrRepairedWithin20m_ReturnsNull()
        {
            // Arrange
            await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.Low, HazardStatus.Rejected, 14.5979, 121.0108);
            await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.Low, HazardStatus.Repaired, 14.59791, 121.0108);

            // Act
            var match = await _hazardService.FindNearbyDuplicateAsync(HazardType.DeepPothole, 14.5979, 121.0108);

            // Assert
            Assert.That(match, Is.Null);
        }

        [Test]
        public async Task WithdrawHazardAsync_OwnReportedWithZeroConfirmations_MarksRejectedAndLogsHistory()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.BrokenSidewalk, HazardSeverity.Low, HazardStatus.Reported, 14.5980, 121.0108, reporterId: "user-1", confirmationCount: 0);

            // Act
            var result = await _hazardService.WithdrawHazardAsync(hazard.Id, "user-1");

            // Assert
            Assert.That(result.Success, Is.True);
            var updated = await _context.Hazards.FindAsync(hazard.Id);
            Assert.That(updated!.Status, Is.EqualTo(HazardStatus.Rejected));
            var history = await _context.StatusHistories.SingleAsync(s => s.HazardId == hazard.Id);
            Assert.That(history.ToStatus, Is.EqualTo(HazardStatus.Rejected));
        }

        [Test]
        public async Task WithdrawHazardAsync_DifferentUser_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.BrokenSidewalk, HazardSeverity.Low, HazardStatus.Reported, 14.5980, 121.0108, reporterId: "user-1", confirmationCount: 0);

            // Act
            var result = await _hazardService.WithdrawHazardAsync(hazard.Id, "user-2");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("own reports"));
        }

        [Test]
        public async Task WithdrawHazardAsync_HasExistingConfirmations_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.BrokenSidewalk, HazardSeverity.Low, HazardStatus.Reported, 14.5980, 121.0108, reporterId: "user-1", confirmationCount: 1);

            // Act
            var result = await _hazardService.WithdrawHazardAsync(hazard.Id, "user-1");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("0 confirmations"));
        }

        [Test]
        public async Task ConfirmAsync_ReporterSelfConfirmation_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.OpenManhole, HazardSeverity.High, HazardStatus.Reported, 14.5973, 121.0099, reporterId: "user-1");

            // Act
            var result = await _hazardService.ConfirmAsync(hazard.Id, "user-1");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.AutoVerified, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("own hazard"));
        }

        [Test]
        public async Task ConfirmAsync_DuplicateConfirmationBySameUser_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.OpenManhole, HazardSeverity.High, HazardStatus.Reported, 14.5973, 121.0099, reporterId: "user-1");
            await _hazardService.ConfirmAsync(hazard.Id, "user-2");

            // Act
            var secondAttempt = await _hazardService.ConfirmAsync(hazard.Id, "user-2");

            // Assert
            Assert.That(secondAttempt.Success, Is.False);
            Assert.That(secondAttempt.ErrorMessage, Does.Contain("already confirmed"));
        }

        [Test]
        public async Task ConfirmAsync_ThirdConfirmationOnReportedHighHazard_AutoVerifiesAndLogsSystemHistory()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.OpenManhole, HazardSeverity.High, HazardStatus.Reported, 14.5973, 121.0099, reporterId: "user-1", confirmationCount: 2);

            // Act
            var result = await _hazardService.ConfirmAsync(hazard.Id, "user-2");

            // Assert
            Assert.That(result.Success, Is.True);
            Assert.That(result.AutoVerified, Is.True);

            var updated = await _context.Hazards.FindAsync(hazard.Id);
            Assert.That(updated!.Status, Is.EqualTo(HazardStatus.Verified));
            Assert.That(updated.ConfirmationCount, Is.EqualTo(3));
            Assert.That(updated.VerifiedAt, Is.Not.Null);
            Assert.That(updated.DueAt, Is.Not.Null);
            Assert.That((updated.DueAt!.Value - updated.VerifiedAt!.Value).TotalDays, Is.EqualTo(7.0).Within(0.01));

            var history = await _context.StatusHistories.SingleAsync(s => s.HazardId == hazard.Id);
            Assert.That(history.FromStatus, Is.EqualTo(HazardStatus.Reported));
            Assert.That(history.ToStatus, Is.EqualTo(HazardStatus.Verified));
            Assert.That(history.ChangedById, Is.Null);
        }

        [Test]
        public async Task ConfirmAsync_RepairedHazard_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.Low, HazardStatus.Repaired, 14.6001, 121.0102, reporterId: "user-1");

            // Act
            var result = await _hazardService.ConfirmAsync(hazard.Id, "user-2");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("Reported or Verified"));
        }

        [Test]
        public async Task ApproveHazardAsync_CriticalReportedHazard_VerifiesSetsDueAtAndDispatchesAlert()
        {
            // Arrange
            await _notificationService.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "PUP Gate",
                Latitude = 14.5980,
                Longitude = 121.0108,
                RadiusMeters = 500
            }, "user-2");
            await _notificationService.SaveSubscriptionAsync(new AlertSubscriptionViewModel
            {
                Label = "Reporter Own Pin",
                Latitude = 14.5980,
                Longitude = 121.0108,
                RadiusMeters = 500
            }, "user-1");

            var hazard = await SeedHazardAsync(HazardType.BrokenSidewalk, HazardSeverity.Critical, HazardStatus.Reported, 14.5984, 121.0108, reporterId: "user-1");

            // Act
            var result = await _hazardService.ApproveHazardAsync(hazard.Id, "admin-1");

            // Assert
            Assert.That(result.Success, Is.True);
            var updated = await _context.Hazards.FindAsync(hazard.Id);
            Assert.That(updated!.Status, Is.EqualTo(HazardStatus.Verified));
            Assert.That((updated.DueAt!.Value - updated.VerifiedAt!.Value).TotalDays, Is.EqualTo(3.0).Within(0.01));

            var notifications = await _context.AlertNotifications.Where(n => n.HazardId == hazard.Id).ToListAsync();
            Assert.That(notifications, Has.Count.EqualTo(1));
            Assert.That(notifications[0].UserId, Is.EqualTo("user-2"));
        }

        [Test]
        public async Task RejectHazardAsync_EmptyReason_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.Medium, HazardStatus.Reported, 14.5979, 121.0108);

            // Act
            var result = await _hazardService.RejectHazardAsync(hazard.Id, "admin-1", "   ");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("reason is required"));
        }

        [Test]
        public async Task RejectHazardAsync_RepairedHazard_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.Medium, HazardStatus.Repaired, 14.5979, 121.0108);

            // Act
            var result = await _hazardService.RejectHazardAsync(hazard.Id, "admin-1", "Duplicate");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("already been marked as Repaired"));
        }

        [Test]
        public async Task ForwardHazardAsync_InvalidOffice_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.OpenManhole, HazardSeverity.High, HazardStatus.Verified, 14.5979, 121.0108);

            // Act
            var result = await _hazardService.ForwardHazardAsync(hazard.Id, "admin-1", "Unknown Office");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("Barangay Hall"));
        }

        [Test]
        public async Task ForwardHazardAsync_ValidOfficeOnVerifiedHazard_SetsOfficeAndLogsHistory()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.OpenManhole, HazardSeverity.High, HazardStatus.Verified, 14.5979, 121.0108);

            // Act
            var result = await _hazardService.ForwardHazardAsync(hazard.Id, "admin-1", "dpwh", "Urgent");

            // Assert
            Assert.That(result.Success, Is.True);
            var updated = await _context.Hazards.FindAsync(hazard.Id);
            Assert.That(updated!.Status, Is.EqualTo(HazardStatus.Forwarded));
            Assert.That(updated.ResponsibleOffice, Is.EqualTo("DPWH"));

            var history = await _context.StatusHistories.SingleAsync(s => s.HazardId == hazard.Id);
            Assert.That(history.ToStatus, Is.EqualTo(HazardStatus.Forwarded));
            Assert.That(history.Note, Does.Contain("DPWH"));
        }

        [Test]
        public async Task MarkRepairedAsync_UnverifiedReportedHazard_ReturnsFailure()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.Low, HazardStatus.Reported, 14.5979, 121.0108);

            // Act
            var result = await _hazardService.MarkRepairedAsync(hazard.Id, "admin-1", "Fixed");

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("Verified or Forwarded"));
        }

        [Test]
        public async Task MarkRepairedAsync_ForwardedHazard_SetsRepairedAtAndLogsHistory()
        {
            // Arrange
            var hazard = await SeedHazardAsync(HazardType.DeepPothole, HazardSeverity.Low, HazardStatus.Forwarded, 14.5979, 121.0108);

            // Act
            var result = await _hazardService.MarkRepairedAsync(hazard.Id, "admin-1", "Patched with asphalt");

            // Assert
            Assert.That(result.Success, Is.True);
            var updated = await _context.Hazards.FindAsync(hazard.Id);
            Assert.That(updated!.Status, Is.EqualTo(HazardStatus.Repaired));
            Assert.That(updated.RepairedAt, Is.Not.Null);
            Assert.That(updated.StaffNote, Is.EqualTo("Patched with asphalt"));

            var history = await _context.StatusHistories.SingleAsync(s => s.HazardId == hazard.Id);
            Assert.That(history.FromStatus, Is.EqualTo(HazardStatus.Forwarded));
            Assert.That(history.ToStatus, Is.EqualTo(HazardStatus.Repaired));
        }

        private async Task<Hazard> SeedHazardAsync(
            HazardType type,
            HazardSeverity severity,
            HazardStatus status,
            double latitude,
            double longitude,
            string reporterId = "user-1",
            int confirmationCount = 0)
        {
            var hazard = new Hazard
            {
                HazardType = type,
                Severity = severity,
                Status = status,
                Latitude = latitude,
                Longitude = longitude,
                PhotoPath = "/uploads/sample.jpg",
                ReporterId = reporterId,
                ConfirmationCount = confirmationCount,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Hazards.Add(hazard);
            await _context.SaveChangesAsync();
            return hazard;
        }
    }
}
