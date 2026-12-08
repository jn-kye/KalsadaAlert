namespace KalsadaAlert.Services
{
    public static class GeoHelper
    {
        private const double EarthRadiusMeters = 6_371_000.0;

        public static double DistanceMeters(double lat1, double lon1, double lat2, double lon2)
        {
            var dLat = DegreesToRadians(lat2 - lat1);
            var dLon = DegreesToRadians(lon2 - lon1);

            var rLat1 = DegreesToRadians(lat1);
            var rLat2 = DegreesToRadians(lat2);

            var sinDLat = Math.Sin(dLat / 2.0);
            var sinDLon = Math.Sin(dLon / 2.0);

            var a = (sinDLat * sinDLat) +
                    Math.Cos(rLat1) * Math.Cos(rLat2) * (sinDLon * sinDLon);

            var c = 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(Math.Max(0.0, 1.0 - a)));
            return EarthRadiusMeters * c;
        }

        private static double DegreesToRadians(double degrees) => degrees * (Math.PI / 180.0);
    }
}
