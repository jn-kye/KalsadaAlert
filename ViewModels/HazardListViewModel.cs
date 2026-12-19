using KalsadaAlert.Models;

namespace KalsadaAlert.ViewModels
{
    public class HazardListViewModel
    {
        public HazardType? SelectedType { get; set; }
        public HazardSeverity? SelectedSeverity { get; set; }
        public HazardStatus? SelectedStatus { get; set; }
        public string? SearchQuery { get; set; }
        public string SortBy { get; set; } = "newest";
        public bool ShowUnverified { get; set; }
        public bool OnlyOverdue { get; set; }

        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public int TotalPages => TotalCount == 0 ? 1 : (int)Math.Ceiling((double)TotalCount / PageSize);
        public List<HazardListItemViewModel> Items { get; set; } = [];
    }

    public class HazardListItemViewModel
    {
        public int Id { get; set; }
        public HazardType HazardType { get; set; }
        public HazardSeverity Severity { get; set; }
        public HazardStatus Status { get; set; }
        public string? LocationNote { get; set; }
        public string PhotoPath { get; set; } = string.Empty;
        public int ConfirmationCount { get; set; }
        public DateTime? DueAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool IsOverdue => (Status == HazardStatus.Verified || Status == HazardStatus.Forwarded) && DueAt.HasValue && DateTime.UtcNow > DueAt.Value;
    }
}
