using Microsoft.AspNetCore.Identity;

namespace KalsadaAlert.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? DisplayName { get; set; }

        public DateTime ConsentAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
