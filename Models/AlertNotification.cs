namespace KalsadaAlert.Models
{
    public class AlertNotification
    {
        public int Id { get; set; }

        public int HazardId { get; set; }
        public Hazard? Hazard { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
