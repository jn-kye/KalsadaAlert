# KalsadaAlert — System Design (ASP.NET Core MVC)

## 1. Architecture Overview

KalsadaAlert is a 100% cost-free, monolithic **ASP.NET Core Web App (MVC)** using **EF Core** and **ASP.NET Core Identity**. All business rules live in C# Services; Controllers stay thin; Views use Razor + Bootstrap 5 + Leaflet.js.

```mermaid
flowchart LR
    Browser["Browser (Razor + Bootstrap 5 + Leaflet.js)"] --> Controllers["MVC Controllers (Home, Hazards, Alerts, Admin)"]
    Controllers --> Identity["ASP.NET Core Identity (Auth & Roles)"]
    Controllers --> Services["Business Services (HazardService, NotificationService, GeoHelper, FileUploadService)"]
    Services --> Db["EF Core ApplicationDbContext (SQL Server LocalDB / SQLite)"]
    Services --> Uploads["wwwroot/uploads (Hazard Photos)"]
```

---

## 2. Recommended Project Structure

```text
KalsadaAlert/
├── Controllers/
│   ├── HomeController.cs        # Public Map, Hazard List, Filters, JSON pins endpoint
│   ├── HazardsController.cs     # Create (+20m check), Details (+Confirm), MyReports, Edit/Withdraw
│   ├── AlertsController.cs      # Manage up to 3 Alert Pins, In-App Notifications Inbox, Mark Read
│   └── AdminController.cs       # [Authorize(Roles = "Admin")] Dashboard, Verify, Reject, Forward, Repaired, NotificationLog
├── Data/
│   ├── ApplicationDbContext.cs  # IdentityDbContext<ApplicationUser> + 5 DbSets + Fluent API constraints
│   └── DbSeeder.cs              # Seeds Roles (Citizen, Admin), demo accounts, sample hazards
├── Models/
│   ├── ApplicationUser.cs
│   ├── Hazard.cs
│   ├── Confirmation.cs
│   ├── AlertSubscription.cs
│   ├── AlertNotification.cs     # In-App Notification record
│   ├── StatusHistory.cs
│   └── Enums.cs                 # HazardType, HazardSeverity, HazardStatus
├── ViewModels/
│   ├── HazardCreateViewModel.cs
│   ├── HazardMapPinDto.cs       # Public-safe DTO (no reporter email/personal data)
│   ├── HazardDetailsViewModel.cs
│   ├── AdminDashboardViewModel.cs
│   └── AlertSubscriptionViewModel.cs
├── Services/
│   ├── GeoHelper.cs             # Haversine distance in meters
│   ├── FileUploadService.cs     # Extension/size validation + GUID save to wwwroot/uploads
│   ├── HazardService.cs         # Duplicate check, confirm, auto-verify, status transitions + history
│   └── NotificationService.cs   # Radius match & In-App Notification creation
├── Views/
│   ├── Home/                    # Index (Map), List
│   ├── Hazards/                 # Create, Details, MyReports, Edit
│   ├── Alerts/                  # Index (Pins + In-App Notifications Inbox)
│   ├── Admin/                   # Dashboard, NotificationLogs
│   └── Shared/                  # _Layout.cshtml (role-aware navbar + unread alert badge)
└── wwwroot/
    ├── uploads/                 # Stored hazard photos (gitignored)
    └── js/                      # map.js (Leaflet rendering & pin picker)
```

---

## 3. Core Flows & Service Logic

### A. Duplicate Prevention (~20 m Check)
- Before saving in `HazardsController.Create` (POST), `HazardService.FindNearbyOpenHazardAsync(type, lat, lng)` queries open hazards (`Reported`, `Verified`, `Forwarded`) of the same `HazardType` and computes distance using `GeoHelper.DistanceMeters(lat1, lon1, lat2, lon2)`.
- If one is within `20 m` and the user hasn't clicked "Submit Anyway", return the view with a warning banner showing the existing hazard's photo and a link to `/Hazards/Details/{id}` to tap **"I see this too"**.

### B. Community Confirmation & Auto-Verification
- `HazardService.ConfirmAsync(hazardId, userId)`:
  1. Reject if user is the reporter or already in `Confirmations`.
  2. Insert `Confirmation` and increment `Hazard.ConfirmationCount`.
  3. If `Status == Reported` and `ConfirmationCount >= 3`:
     - Set `Status = Verified`, `VerifiedAt = DateTime.UtcNow`, `DueAt = VerifiedAt.AddDays(targetDays)`.
     - Append `StatusHistory` (`ChangedById = null`, Note: `"Auto-verified by 3 community confirmations"`).
     - If `Severity == Critical`, call `NotificationService.DispatchCriticalNotificationsAsync(hazard)`.

### C. Repair Countdown (No Extra Table)
- Fixed target days in `HazardService`:
  - `Critical` → 3 days | `High` → 7 days | `Medium` → 14 days | `Low` → 30 days
- Computed in `HazardDetailsViewModel`:
  - `DaysRemaining = (DueAt - DateTime.UtcNow).Days`
  - `IsOverdue = Status is (Verified or Forwarded) && DateTime.UtcNow > DueAt`

### D. In-App Notification Dispatch (100% Cost-Free)
- Triggered only when a `Critical` hazard transitions to `Verified`.
- `NotificationService` loads active `AlertSubscriptions`, filters via `GeoHelper.DistanceMeters <= sub.RadiusMeters`, and for each unique user inserts one `AlertNotification` row (`IsRead = false`).
- The navbar shows an unread count badge for logged-in Citizens, and clicking **My Alerts** displays the notification cards with direct links to the Hazard Details page.

---

## 4. Security & Privacy Checklist
- **Public Privacy:** Never return `ApplicationUser.Email` in `HazardMapPinDto` or public Views; always render `"Reported by a resident"`.
- **Authorization:** `[Authorize]` on `Hazards/Create`, `Confirm`, `MyReports`, `Alerts`; `[Authorize(Roles = "Admin")]` on `AdminController`.
- **Ownership:** Verify `hazard.ReporterId == currentUserId` before `Edit`/`Withdraw`, and `sub.UserId == currentUserId` before deleting an alert pin or marking a notification read.
- **Forms & Uploads:** `[ValidateAntiForgeryToken]` on all POST actions; allowlist `.jpg/.jpeg/.png/.webp`, max `5 MB`, save with `Guid.NewGuid()` filename.
