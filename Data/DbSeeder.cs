using KalsadaAlert.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KalsadaAlert.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = ["Admin", "Citizen"];

            foreach (var role in roles )
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));

            await SeedUserAsync(userManager, "admin@kalsadaalert.local", "Admin123!", "KalsadaAlert Admin", "Admin");
            await SeedUserAsync(userManager, "citizen1@kalsadaalert.local", "Citizen123!", "Juan Dela Cruz", "Citizen");
            await SeedUserAsync(userManager, "citizen2@kalsadaalert.local", "Citizen123!", "Maria Santos", "Citizen");
            await SeedUserAsync(userManager, "citizen3@kalsadaalert.local", "Citizen123!", "Pedro Reyes", "Citizen");

            var context = services.GetRequiredService<ApplicationDbContext>();
            await SeedHazardsAsync(context, userManager);

        }

        private static async Task SeedUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string displayname,
            string role)
        {
            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser != null)
                return;

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = displayname,
                ConsentAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, role);
        }

        private static async Task SeedHazardsAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            if (await context.Hazards.AnyAsync())
                return;

            var admin = await userManager.FindByEmailAsync("admin@kalsadaalert.local");
            var citizen1 = await userManager.FindByEmailAsync("citizen1@kalsadaalert.local");
            var citizen2 = await userManager.FindByEmailAsync("citizen2@kalsadaalert.local");
            var citizen3 = await userManager.FindByEmailAsync("citizen3@kalsadaalert.local");

            if (citizen1 is null || citizen2 is null || citizen3 is null)
                return;

            var now = DateTime.UtcNow;

            var hazards = new List<Hazard>
            {
                new()
                {
                    HazardType = HazardType.OpenManhole,
                    Severity = HazardSeverity.Critical,
                    Latitude = 14.5979,
                    Longitude = 121.0108,
                    LocationNote = "In front of PUP Main Gate, Anonas St.",
                    Description = "Uncovered drainage manhole right beside the pedestrian lane.",
                    PhotoPath = "/uploads/sample-manhole.jpg",
                    Status = HazardStatus.Verified,
                    ReporterId = citizen1.Id,
                    ConfirmationCount = 3,
                    VerifiedAt = now.AddDays(-5),
                    DueAt = now.AddDays(-2),
                    CreatedAt = now.AddDays(-6),
                    UpdatedAt = now.AddDays(-5)
                },
                new()
                {
                    HazardType = HazardType.CollapsedPavement,
                    Severity = HazardSeverity.Critical,
                    Latitude = 14.5992,
                    Longitude = 121.0121,
                    LocationNote = "Teresa St. near PUP Lagoon entrance",
                    Description = "Sunken asphalt section causing vehicles to swerve.",
                    PhotoPath = "/uploads/sample-collapsed.jpg",
                    Status = HazardStatus.Forwarded,
                    ReporterId = citizen2.Id,
                    ConfirmationCount = 4,
                    ResponsibleOffice = "DPWH",
                    VerifiedAt = now.AddDays(-1),
                    DueAt = now.AddDays(2),
                    StaffNote = "Escalated to DPWH Manila District.",
                    CreatedAt = now.AddDays(-2),
                    UpdatedAt = now.AddDays(-1)
                },
                new()
                {
                    HazardType = HazardType.DeepPothole,
                    Severity = HazardSeverity.High,
                    Latitude = 14.5968,
                    Longitude = 121.0115,
                    LocationNote = "Pureza St. corner Ramon Magsaysay Blvd.",
                    Description = "Deep pothole filled with rainwater, hazardous for motorcycles.",
                    PhotoPath = "/uploads/sample-pothole.jpg",
                    Status = HazardStatus.Verified,
                    ReporterId = citizen3.Id,
                    ConfirmationCount = 3,
                    VerifiedAt = now.AddDays(-2),
                    DueAt = now.AddDays(5),
                    CreatedAt = now.AddDays(-3),
                    UpdatedAt = now.AddDays(-2)
                },
                new()
                {
                    HazardType = HazardType.BrokenSidewalk,
                    Severity = HazardSeverity.Medium,
                    Latitude = 14.5985,
                    Longitude = 121.0094,
                    LocationNote = "Old Sta. Mesa St. near bakery",
                    Description = "Cracked and uneven sidewalk concrete slabs.",
                    PhotoPath = "/uploads/sample-sidewalk.jpg",
                    Status = HazardStatus.Forwarded,
                    ReporterId = citizen1.Id,
                    ConfirmationCount = 3,
                    ResponsibleOffice = "City Engineering Office",
                    VerifiedAt = now.AddDays(-4),
                    DueAt = now.AddDays(10),
                    CreatedAt = now.AddDays(-5),
                    UpdatedAt = now.AddDays(-3)
                },
                new()
                {
                    HazardType = HazardType.OpenManhole,
                    Severity = HazardSeverity.High,
                    Latitude = 14.5973,
                    Longitude = 121.0099,
                    LocationNote = "Hipodromo St., Sta. Mesa",
                    Description = "Damaged metal grate over storm drain.",
                    PhotoPath = "/uploads/sample-grate.jpg",
                    Status = HazardStatus.Reported,
                    ReporterId = citizen2.Id,
                    ConfirmationCount = 2,
                    CreatedAt = now.AddHours(-12),
                    UpdatedAt = now.AddHours(-12)
                },
                new()
                {
                    HazardType = HazardType.DeepPothole,
                    Severity = HazardSeverity.Low,
                    Latitude = 14.6001,
                    Longitude = 121.0102,
                    LocationNote = "Magsaysay Blvd. service road",
                    Description = "Small surface pothole near jeepney stop.",
                    PhotoPath = "/uploads/sample-repaired.jpg",
                    Status = HazardStatus.Repaired,
                    ReporterId = citizen3.Id,
                    ConfirmationCount = 3,
                    ResponsibleOffice = "Barangay Hall",
                    VerifiedAt = now.AddDays(-10),
                    DueAt = now.AddDays(20),
                    RepairedAt = now.AddDays(-1),
                    StaffNote = "Patched with cold-mix asphalt by barangay crew.",
                    CreatedAt = now.AddDays(-11),
                    UpdatedAt = now.AddDays(-1)
                },
                new()
                {
                    HazardType = HazardType.BrokenSidewalk,
                    Severity = HazardSeverity.Low,
                    Latitude = 14.5964,
                    Longitude = 121.0126,
                    LocationNote = "Near PNR Sta. Mesa tracks",
                    Description = "Reported uneven curb.",
                    PhotoPath = "/uploads/sample-rejected.jpg",
                    Status = HazardStatus.Rejected,
                    ReporterId = citizen1.Id,
                    ConfirmationCount = 1,
                    StaffNote = "Unable to locate hazard on site inspection.",
                    CreatedAt = now.AddDays(-4),
                    UpdatedAt = now.AddDays(-3)
                },
                new()
                {
                    HazardType = HazardType.CollapsedPavement,
                    Severity = HazardSeverity.High,
                    Latitude = 14.6012,
                    Longitude = 121.0145,
                    LocationNote = "Ramon Magsaysay Blvd. near V. Mapa LRT",
                    Description = "Severely cracked and sinking asphalt along the outer lane.",
                    PhotoPath = "/uploads/sample-collapsed2.jpg",
                    Status = HazardStatus.Verified,
                    ReporterId = citizen2.Id,
                    ConfirmationCount = 3,
                    VerifiedAt = now.AddDays(-10),
                    DueAt = now.AddDays(-3),
                    CreatedAt = now.AddDays(-11),
                    UpdatedAt = now.AddDays(-10)
                },
                new()
                {
                    HazardType = HazardType.DeepPothole,
                    Severity = HazardSeverity.Critical,
                    Latitude = 14.5955,
                    Longitude = 121.0138,
                    LocationNote = "P. Sanchez St. near Sta. Mesa Market",
                    Description = "Wide, deep pothole in the middle of the intersection posing danger to riders.",
                    PhotoPath = "/uploads/sample-pothole2.jpg",
                    Status = HazardStatus.Verified,
                    ReporterId = citizen3.Id,
                    ConfirmationCount = 4,
                    VerifiedAt = now.AddDays(-1),
                    DueAt = now.AddDays(2),
                    CreatedAt = now.AddDays(-2),
                    UpdatedAt = now.AddDays(-1)
                },
                new()
                {
                    HazardType = HazardType.BrokenSidewalk,
                    Severity = HazardSeverity.Medium,
                    Latitude = 14.6006,
                    Longitude = 121.0119,
                    LocationNote = "Altura St. corner Ramon Magsaysay Blvd.",
                    Description = "Broken concrete sidewalk slabs creating a tripping hazard for pedestrians.",
                    PhotoPath = "/uploads/sample-sidewalk2.jpg",
                    Status = HazardStatus.Reported,
                    ReporterId = citizen1.Id,
                    ConfirmationCount = 1,
                    CreatedAt = now.AddHours(-6),
                    UpdatedAt = now.AddHours(-6)
                },
                new()
                {
                    HazardType = HazardType.CollapsedPavement,
                    Severity = HazardSeverity.Medium,
                    Latitude = 14.6021,
                    Longitude = 121.0156,
                    LocationNote = "Santol St. near UERM",
                    Description = "Previously collapsed road section patched with fresh asphalt.",
                    PhotoPath = "/uploads/sample-repaired2.jpg",
                    Status = HazardStatus.Repaired,
                    ReporterId = citizen2.Id,
                    ConfirmationCount = 3,
                    ResponsibleOffice = "DPWH",
                    VerifiedAt = now.AddDays(-12),
                    DueAt = now.AddDays(2),
                    RepairedAt = now.AddDays(-2),
                    StaffNote = "Resurfaced and reopened to traffic.",
                    CreatedAt = now.AddDays(-13),
                    UpdatedAt = now.AddDays(-2)
                }
            };

            context.Hazards.AddRange(hazards);
            await context.SaveChangesAsync();

            var histories = hazards.Select(h => new StatusHistory
            {
                HazardId = h.Id,
                FromStatus = HazardStatus.Reported,
                ToStatus = h.Status,
                ChangedById = h.Status == HazardStatus.Reported ? h.ReporterId : admin?.Id,
                Note = h.StaffNote ?? "Seeded sample hazard.",
                ChangedAt = h.UpdatedAt
            }).ToList();

            context.StatusHistories.AddRange(histories);
            await context.SaveChangesAsync();
        }
    }
}
