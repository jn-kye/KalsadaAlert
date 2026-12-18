using KalsadaAlert.Services;

namespace KalsadaAlert.Tests
{
    [TestFixture]
    public class GeoHelperTests
    {
        [Test]
        public void DistanceMeters_SameCoordinates_ReturnsZero()
        {
            // Arrange
            const double lat = 14.5979;
            const double lon = 121.0108;

            // Act
            var distance = GeoHelper.DistanceMeters(lat, lon, lat, lon);

            // Assert
            Assert.That(distance, Is.EqualTo(0.0).Within(0.0001));
        }

        [Test]
        public void DistanceMeters_TenMetersNorthOfPupManila_ReturnsApproximatelyTenMeters()
        {
            // Arrange
            const double lat1 = 14.5968;
            const double lon1 = 121.0115;
            const double lat2 = 14.59689;
            const double lon2 = 121.0115;

            // Act
            var distance = GeoHelper.DistanceMeters(lat1, lon1, lat2, lon2);

            // Assert
            Assert.That(distance, Is.EqualTo(10.0).Within(0.5));
        }

        [Test]
        public void DistanceMeters_HundredMetersApart_ReturnsAccurateDistance()
        {
            // Arrange
            const double lat1 = 14.5979;
            const double lon1 = 121.0108;
            const double lat2 = 14.5988;
            const double lon2 = 121.0108;

            // Act
            var distance = GeoHelper.DistanceMeters(lat1, lon1, lat2, lon2);

            // Assert
            Assert.That(distance, Is.EqualTo(100.0).Within(1.5));
        }

        [Test]
        public void DistanceMeters_SwappedPoints_IsSymmetric()
        {
            // Arrange
            const double latA = 14.5979;
            const double lonA = 121.0108;
            const double latB = 14.5992;
            const double lonB = 121.0121;

            // Act
            var ab = GeoHelper.DistanceMeters(latA, lonA, latB, lonB);
            var ba = GeoHelper.DistanceMeters(latB, lonB, latA, lonA);

            // Assert
            Assert.That(ab, Is.EqualTo(ba).Within(0.0001));
        }

        [Test]
        public void DistanceMeters_AntipodalPoints_DoesNotReturnNaN()
        {
            // Arrange
            const double lat1 = 0.0;
            const double lon1 = 0.0;
            const double lat2 = 0.0;
            const double lon2 = 180.0;

            // Act
            var distance = GeoHelper.DistanceMeters(lat1, lon1, lat2, lon2);

            // Assert
            Assert.That(double.IsNaN(distance), Is.False);
            Assert.That(distance, Is.GreaterThan(20_000_000.0));
        }
    }
}
