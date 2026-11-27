namespace KalsadaAlert.Models
{
    public class Hazard
    {
        public int Id { get; set; }

        public HazardType HazardType { get; set; }
        public HazardSeverity Severity { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string? LocationNote { get; set; }
        public string? Description { get; set; }
        public string PhotoPath { get; set; } = string.Empty;

        public HazardStatus Status { get; set; } = HazardStatus.Reported;

        public string ReporterId { get; set; } = string.Empty;
        public ApplicationUser? Reporter { get; set; }

        public int ConfirmationCount { get; set; }

        public string? ResponsibleOffice { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public DateTime? DueAt { get; set; }
        public DateTime? RepairedAt { get; set; }
        public string? StaffNote { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

