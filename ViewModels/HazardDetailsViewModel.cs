using KalsadaAlert.Models;

namespace KalsadaAlert.ViewModels
{
    public class HazardDetailsViewModel
    {
        public int Id { get; set; }
        public HazardType HazardType { get; set; }
        public HazardSeverity Severity { get; set; }
        public HazardStatus Status { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? LocationNote { get; set; }
        public string? Description { get; set; }
        public string PhotoPath { get; set; } = string.Empty;
        public int ConfirmationCount { get; set; }
        public string? ResponsibleOffice { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public DateTime? DueAt { get; set; }
        public DateTime? RepairedAt { get; set; }
        public string? StaffNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string ReporterDisplay { get; set; } = "Reported by a resident";

        public bool CanConfirm { get; set; }
        public bool HasConfirmed { get; set; }
        public bool IsOwner { get; set; }
        public bool IsOverdue => (Status == HazardStatus.Verified || Status == HazardStatus.Forwarded) && DueAt.HasValue && DateTime.UtcNow > DueAt.Value;
        public List<StatusHistoryItemViewModel> StatusHistory { get; set; } = []; 
    }

    public class StatusHistoryItemViewModel
    {
        public HazardStatus FromStatus { get; set; }
        public HazardStatus ToStatus { get; set; }
        public string ChangedByDisplay { get; set; } = "System";
        public string? Note { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
