namespace KalsadaAlert.Models
{
    public class StatusHistory
    {
        public int Id { get; set; }

        public int HazardId { get; set; }
        public Hazard? Hazard { get; set; }

        public HazardStatus FromStatus { get; set; }
        public HazardStatus ToStatus { get; set; }

        public string? ChangedById { get; set; }
        public ApplicationUser? ChangedBy { get; set; }

        public string? Note { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
