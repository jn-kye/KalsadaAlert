namespace KalsadaAlert.Models
{
    public enum HazardType
    {
        OpenManhole = 1,
        DeepPothole = 2,
        CollapsedPavement = 3,
        BrokenSidewalk = 4
    }

    public enum HazardSeverity
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum HazardStatus
    {
        Reported = 1,
        Verified = 2,
        Forwarded = 3,
        Repaired = 4,
        Rejected = 5
    }
}
