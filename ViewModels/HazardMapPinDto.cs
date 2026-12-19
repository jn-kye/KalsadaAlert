namespace KalsadaAlert.ViewModels
{
    public class HazardMapPinDto
    {
        public int Id {  get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string HazardType { get; set; } = string.Empty;
        public string Severity {  get; set; } = string.Empty;
        public string Status {  get; set; } = string.Empty;
        public string PhotoPath { get; set; } = string.Empty;
        public string? LocationNote {  get; set; }
        public string? Description { get; set; }
        public int ConfirmationCount { get; set; }
        public DateTime? DueAt { get; set; }
    }
}
