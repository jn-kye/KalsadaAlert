using KalsadaAlert.Models;

namespace KalsadaAlert.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalReported { get; set; }
        public int TotalVerified { get; set; }
        public int TotalForwarded { get; set; }
        public int TotalOverdue { get; set; }
        public int TotalRepaired { get; set; }
        public HazardStatus? SelectedStatus { get; set; }
        public HazardSeverity? SelectedSeverity { get; set; }
        public bool OnlyOverdue { get; set; }
        public string? SearchQuery { get; set; }
        public List<AdminHazardItemViewModel> Hazards { get; set; } = [];
    }

    public class AdminHazardItemViewModel
    {
        public int Id { get; set; }
        public HazardType HazardType { get; set; }
        public HazardSeverity Severity { get; set; }
        public HazardStatus Status { get; set; }
        public string? LocationNote { get; set; }
        public int ConfirmationCount { get; set; }
        public string? ResponsibleOffice { get; set; }
        public string? StaffNote { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public DateTime? DueAt { get; set; }
        public DateTime? RepairedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsOverdue =>
            (Status == HazardStatus.Verified || Status == HazardStatus.Forwarded)
            && DueAt.HasValue
            && DateTime.UtcNow > DueAt.Value;
    }

    public class AdminNotificationLogItemViewModel
    {
        public int Id { get; set; }
        public int HazardId { get; set; }
        public HazardType HazardType { get; set; }
        public string? LocationNote { get; set; }
        public string RecipientDisplay { get; set; } = "Resident";
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
