using System.ComponentModel.DataAnnotations;
using KalsadaAlert.Models;

namespace KalsadaAlert.ViewModels
{
    public class HazardCreateViewModel
    {
        [Required(ErrorMessage = "Please select a hazard type.")]
        [Display(Name = "Hazard Type")]
        public HazardType HazardType { get; set; }

        [Required(ErrorMessage = "Please select a severity level.")]
        [Display(Name = "Severity")]
        public HazardSeverity Severity { get; set; }

        [Required(ErrorMessage = "Please pin a location on the map.")]
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "Please pin the location on the map.")]
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
        public double? Longitude { get; set; }

        [StringLength(200, ErrorMessage = "Landmark note cannot exceed 200 characters.")]
        [Display(Name = "Nearby Landmark (Optional)")]
        public string? LocationNote { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        [Display(Name = "Description (Optional)")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Please upload a photo of the hazard.")]
        [Display(Name = "Hazard Photo")]
        public IFormFile? Photo { get; set; }

        public bool ConfirmDuplicateOverride { get; set; }

        public string? PreservedPhotoPath { get; set; }
    }
}
