# System Design

Monolithic ASP.NET Core Web App (MVC) with EF Core and ASP.NET Core Identity. Business rules live in Services; Controllers stay thin; Views use Razor, Bootstrap 5, and Leaflet.js.

## Project Structure

```text
KalsadaAlert/
├── Controllers/
│   ├── HomeController.cs            # Public map, hazard list, filters, /Home/MapPins JSON
│   ├── HazardsController.cs         # Create (+20m check), Details, Confirm, MyReports, Edit
│   ├── AlertsController.cs          # Alert pins (max 3), in-app inbox, mark-as-read
│   └── AdminController.cs           # [Authorize(Roles="Admin")] dashboard, actions, logs
├── Data/
│   ├── ApplicationDbContext.cs      # IdentityDbContext + 5 DbSets + unique indexes
│   └── DbSeeder.cs                  # Roles, demo accounts, PUP-Manila sample hazards
├── Models/
│   ├── ApplicationUser.cs           # IdentityUser + DisplayName, ConsentAt
│   ├── Hazard.cs                    # Core hazard entity
│   ├── Confirmation.cs              # "I see this too" join record
│   ├── AlertSubscription.cs         # User alert pin and radius (100m-1000m)
│   ├── AlertNotification.cs         # In-app notification record
│   ├── StatusHistory.cs             # Append-only status audit trail
│   └── Enums.cs                     # HazardType, HazardSeverity, HazardStatus
├── ViewModels/
│   ├── HazardCreateViewModel.cs     # Report form input + validation
│   ├── HazardMapPinDto.cs           # Public-safe JSON payload (no reporter email)
│   ├── HazardDetailsViewModel.cs    # Details, countdown, timeline, confirm state
│   ├── AdminDashboardViewModel.cs   # KPIs and prioritized hazard list
│   └── AlertSubscriptionViewModel.cs# Pin input and inbox view model
├── Services/
│   ├── GeoHelper.cs                 # Haversine distance in meters
│   ├── FileUploadService.cs         # Extension/size checks + GUID save to wwwroot/uploads
│   ├── HazardService.cs             # 20m check, confirm, auto-verify, status transitions
│   └── NotificationService.cs       # Radius match and in-app notification creation
├── Views/
│   ├── Home/                        # Index (Map), List
│   ├── Hazards/                     # Create, Details, MyReports, Edit
│   ├── Alerts/                      # Index (Pins + Inbox)
│   ├── Admin/                       # Dashboard, Notifications
│   └── Shared/                      # _Layout.cshtml (role-aware navbar + unread badge)
└── wwwroot/
    ├── uploads/                     # Saved hazard photos (gitignored)
    └── js/                          # map.js (Leaflet map rendering and pin picker)
```

## Core Flows

### Duplicate Warning (~20 m)
- `HazardService.FindNearbyOpenHazardAsync(type, lat, lng)` checks open hazards (`Reported`, `Verified`, `Forwarded`) of the same `HazardType` via `GeoHelper.DistanceMeters`.
- If a match is within `20 m` and the user has not confirmed override, return the form with a warning banner linking to `/Hazards/Details/{id}`.

### Confirmation & Auto-Verification
- `HazardService.ConfirmAsync(hazardId, userId)` blocks self-confirmation and duplicate confirmation.
- Inserts `Confirmation` and increments `Hazard.ConfirmationCount`.
- At `ConfirmationCount >= 3` on a `Reported` hazard: sets `Status = Verified`, `VerifiedAt = UtcNow`, `DueAt = VerifiedAt.AddDays(targetDays)`, appends `StatusHistory` (`ChangedById = null`), and calls `NotificationService` if `Severity == Critical`.

### Repair Countdown
- Fixed target days: `Critical = 3`, `High = 7`, `Medium = 14`, `Low = 30`.
- `IsOverdue = Status is (Verified or Forwarded) && DateTime.UtcNow > DueAt`.

### In-App Notifications
- Triggered only on `Reported -> Verified` when `Severity == Critical`.
- `NotificationService` filters active `AlertSubscriptions` where `GeoHelper.DistanceMeters <= sub.RadiusMeters` and inserts one `AlertNotification` per unique `(HazardId, UserId)`.

## Security & Privacy Rules

- Public views and `/Home/MapPins` never expose `ApplicationUser.Email`; render `"Reported by a resident"`.
- `[Authorize]` on Citizen actions; `[Authorize(Roles = "Admin")]` on `AdminController`.
- Ownership checks (`UserId == currentUserId`) on report edit/withdraw, pin delete, and mark-as-read.
- `[ValidateAntiForgeryToken]` on all POST actions; allowlisted image extensions (`.jpg`, `.jpeg`, `.png`, `.webp`), `5 MB` max, GUID filenames.
