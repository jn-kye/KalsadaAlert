namespace KalsadaAlert.Models
{
    public class Confirmation
    {
        public int Id { get; set; }

        public int HazardId { get; set; }
        public Hazard? Hazard { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

