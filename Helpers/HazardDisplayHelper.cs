using KalsadaAlert.Models;

namespace KalsadaAlert.Helpers
{
    /// <summary>
    /// Shared display labels and Bootstrap badge classes for hazard views.
    /// </summary>
    public static class HazardDisplayHelper
    {
        public static string FormatHazardType(HazardType type) => type switch
        {
            HazardType.OpenManhole => "Open Manhole",
            HazardType.DeepPothole => "Deep Pothole",
            HazardType.CollapsedPavement => "Collapsed Pavement",
            HazardType.BrokenSidewalk => "Broken Sidewalk",
            _ => type.ToString()
        };

        public static string SeverityBadgeClass(HazardSeverity severity) => severity switch
        {
            HazardSeverity.Critical => "badge-severity-critical",
            HazardSeverity.High => "badge-severity-high",
            HazardSeverity.Medium => "badge-severity-medium",
            HazardSeverity.Low => "badge-severity-low",
            _ => "bg-secondary"
        };

        public static string StatusBadgeClass(HazardStatus status) => status switch
        {
            HazardStatus.Reported => "bg-secondary",
            HazardStatus.Verified => "bg-primary",
            HazardStatus.Forwarded => "bg-info text-dark",
            HazardStatus.Repaired => "bg-success",
            HazardStatus.Rejected => "bg-danger",
            _ => "bg-secondary"
        };
    }
}
