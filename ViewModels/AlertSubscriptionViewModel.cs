using System.ComponentModel.DataAnnotations;
using KalsadaAlert.Models;

namespace KalsadaAlert.ViewModels
{
    public class AlertSubscriptionViewModel
    {
        [Required(ErrorMessage = "Please enter a label.")]
        [StringLength(50, ErrorMessage = "Label cannot exceed 50 characters.")]
        [Display(Name = "Area Label")]
        public string Label { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please pin a location on the map.")]
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "Please pin the location on the map.")]
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
        public double? Longitude { get; set; }

        [Range(100, 1000, ErrorMessage = "Radius must be between 100 and 1000 meters.")]
        [Display(Name = "Alert Radius (meters)")]
        public int RadiusMeters { get; set; } = 500;
    }

    public class AlertsIndexViewModel
    {
        public AlertSubscriptionViewModel NewPin { get; set; } = new();
        public List<AlertSubscription> Subscriptions { get; set; } = [];
        public List<AlertNotification> Notifications { get; set; } = [];

        public int MaxPins => 3;
        public bool CanAddMorePins => Subscriptions.Count < MaxPins;
        public int UnreadCount => Notifications.Count(n => !n.IsRead);
    }
}
