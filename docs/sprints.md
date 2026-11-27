# Sprint Plan & Team Task Guide

Incremental 6-sprint build plan for **KalsadaAlert**. Each task includes specific files to touch, exact responsibilities, input/output contracts, and verification criteria to prevent team conflicts.

---

## Anti-Conflict Golden Rules for the Team

1. **Single Database Shepherd (Rc Fritz):** Only Rc creates and edits entity classes, `DbContext`, and runs `dotnet ef migrations add`. Teammates pull migrations and run `dotnet ef database update`.
2. **Contract-First ViewModels:** ViewModels in `ViewModels/` must be committed before frontend and backend begin coding their respective views and controllers.
3. **No Cross-File Collisions:**
   - **Kylle:** `Controllers/`, `Services/` core logic, `Program.cs`
   - **Rc:** `Data/`, `Models/`, `ViewModels/`, service query implementations
   - **Lorenz:** `Views/Home/`, `Views/Shared/`, `Views/Admin/`, CSS/theme
   - **Louis:** `Views/Hazards/`, `Views/Alerts/`, client-side JS pin pickers, QA
4. **Computed Overdue Rule:** `Overdue` is NOT an enum value in `HazardStatus`. It is a computed query: `(Status == Verified || Status == Forwarded) && DateTime.UtcNow > DueAt`.
5. **Pinned Versions:** Use .NET SDK 10.0.x and install the EF tool with `dotnet tool install --global dotnet-ef --version 10.0.12`. Do not install version 11.0.0.

---

## Roadmap Overview

```text
Sprints/
├── Sprint 1/    # Setup, Identity auth, EF Core schema (all tables), base layout
├── Sprint 2/    # Centralized report system (Create + photo upload, details, list)
├── Sprint 3/    # Leaflet.js map, /Home/MapPins API, ~20m duplicate warning + override
├── Sprint 4/    # "I see this too" verification, auto-verify at 3, StatusHistory timeline
├── Sprint 5/    # In-app notifications (Alert pins 100m-1000m, Critical match dispatch)
└── Sprint 6/    # Admin dashboard, status actions, QA test matrix & demo polish
```

---

## Sprint 1: Setup, Auth & Database Foundation

**Goal:** Everyone can clone, run the app, register/login with roles (`Citizen`, `Admin`), and view the responsive base layout.

| Owner | Task Summary | Deliverable |
| :--- | :--- | :--- |
| **Kylle** | Scaffold ASP.NET Core MVC + Identity skeleton | Working runnable project on `main` branch |
| **Rc Fritz** | Models, DbContext (all 5 tables + constraints), Initial Migration, DbSeeder | Migrated database with seeded roles and PUP-Manila data |
| **Lorenz** | `_Layout.cshtml`, Bootstrap 5 theme, role-aware navbar | Responsive base navigation and app layout |
| **Louis** | Register view customization (Privacy consent + DisplayName), QA setup | User onboarding forms & test checklist |

### Sprint 1 Detailed Task Cards

#### Task 1.1: John Kylle (Backend Lead)
- **Task:** Solution scaffolding and Identity configuration.
- **Files to touch:** `KalsadaAlert.csproj`, `Program.cs`, `appsettings.json`.
- **What to do:**
  1. Initialize ASP.NET Core MVC solution with Identity. Pinned versions: .NET 10 (SDK 10.0.x), EF Core 10.0.12, SQLite.
  2. Configure cookie authentication with access denied and login redirection paths.
  3. Ensure `.gitignore` ignores `bin/`, `obj/`, `appsettings.Development.json` secrets, and `wwwroot/uploads/*`.
  4. Push the base clean build to `main` so Rc, Lorenz, and Louis can pull before creating feature branches.
- **Definition of Done:** `dotnet run` starts the default template without errors.

#### Task 1.2: Rc Fritz (Backend & Database)
- **Task:** Create all domain models, `ApplicationDbContext`, initial migration, and `DbSeeder`.
- **Files to touch:** `Models/*.cs`, `Data/ApplicationDbContext.cs`, `Data/DbSeeder.cs`, `Migrations/`.
- **What to do:**
  1. Pull Kylle's clean scaffold from `main`.
  2. Create `ApplicationUser` inheriting from `IdentityUser` with `DisplayName`, `ConsentAt`, and `CreatedAt`.
  3. Create `Enums.cs`: `HazardType`, `HazardSeverity`, `HazardStatus`.
  4. Create 5 entity classes: `Hazard`, `Confirmation`, `AlertSubscription`, `AlertNotification`, `StatusHistory`.
  5. In `ApplicationDbContext`, configure composite unique indexes:
     - `Confirmation`: unique on `(HazardId, UserId)`
     - `AlertNotification`: unique on `(HazardId, UserId)`
     - `Hazard`: composite index on `(Status, Severity, HazardType, CreatedAt)`
     - Set `DeleteBehavior.Restrict` on `Hazard`, `StatusHistory`, and `AlertNotification`.
  6. Run `dotnet ef migrations add InitialCreate` and verify the snapshot.
  7. Implement `DbSeeder.cs`: create `Admin` and `Citizen` roles, seed default admin (`admin@kalsadaalert.local`) and citizen accounts, and seed 6–8 sample hazards around PUP-Manila (`14.5979, 121.0108`).
- **Definition of Done:** Running `dotnet ef database update` succeeds and seeded records appear in the database.

#### Task 1.3: John Lorenz (Frontend & UI/UX)
- **Task:** Responsive `_Layout.cshtml` with role-aware navbar.
- **Files to touch:** `Views/Shared/_Layout.cshtml`, `wwwroot/css/site.css`.
- **What to do:**
  1. Build a clean Bootstrap 5 navbar showing Brand logo and main links: *Map*, *Browse Hazards*, *Report Hazard*, *My Alerts*.
  2. Implement role-aware navigation:
     - Visitors see: *Login*, *Register*.
     - Citizens see: *Report Hazard*, *My Reports*, *My Alerts*, *Logout*.
     - Admins see: *Admin Dashboard*, *Logout*.
  3. Prepare navbar placeholder for the unread alert notification badge (Sprint 5).
- **Definition of Done:** Mobile hamburger menu toggles cleanly; layout renders consistently across desktop and mobile.

#### Task 1.4: Louis Martin (Frontend & QA)
- **Task:** Custom Register view and QA checklist creation.
- **Files to touch:** `Areas/Identity/Pages/Account/Register.cshtml`, `docs/qa_test_matrix.md`.
- **What to do:**
  1. Scaffold/customize the Register view to include optional `DisplayName` and a mandatory Data Privacy Consent checkbox.
  2. Add client-side validation preventing form submission unless the consent checkbox is checked.
  3. Draft `qa_test_matrix.md` with initial test cases for authentication, input validation, and role redirection.
- **Definition of Done:** Submitting registration without consent fails with an error message; valid registration logs in as `Citizen`.

---

## Sprint 2: Centralized Report System

**Goal:** Citizens can submit hazard reports with photos, view details, search/filter the public list, and manage their own submissions.

| Owner | Task Summary | Deliverable |
| :--- | :--- | :--- |
| **Rc Fritz** | Define ViewModels and build repository/query methods in `HazardService` | Clean data access methods for report CRUD |
| **Kylle** | Build `FileUploadService` and `HazardsController` actions | Controller endpoints for Create, Details, MyReports, Withdraw |
| **Lorenz** | Build `Hazards/Details.cshtml` and `Home/List.cshtml` Razor views | Styled details and public list views |
| **Louis** | Build `Hazards/Create.cshtml` and `Hazards/MyReports.cshtml` | Interactive form with image preview and user dashboard |

### Sprint 2 Detailed Task Cards

#### Task 2.1: Rc Fritz (Backend & Database)
- **Task:** Define ViewModels and data query methods for Hazard lifecycle.
- **Files to touch:** `ViewModels/HazardCreateViewModel.cs`, `ViewModels/HazardListViewModel.cs`, `ViewModels/HazardDetailsViewModel.cs`, `Services/HazardService.cs`.
- **What to do:**
  1. Create `HazardCreateViewModel`: `HazardType`, `Severity`, `Latitude`, `Longitude`, `LocationNote`, `Description`, `Photo` (`IFormFile`), and `ConfirmDuplicateOverride` (`bool`).
  2. Create `HazardDetailsViewModel` with safe display fields (strictly no reporter email!).
  3. In `HazardService.cs`, implement:
     - `CreateHazardAsync`: saves hazard, creates initial `StatusHistory` record (`FromStatus = Reported, ToStatus = Reported, Note = "Initial report submitted"`).
     - `GetPagedHazardsAsync`: supports filtering by `HazardType`, `Severity`, `Status`, landmark search, and pagination.
     - `GetCitizenReportsAsync(userId)`: returns reports submitted by the logged-in citizen.
     - `WithdrawHazardAsync(hazardId, userId)`: verifies ownership; if status is `Reported` with 0 confirmations, updates status to `Rejected` with note `"Withdrawn by reporter"`.
- **Definition of Done:** Queries execute efficiently without throwing N+1 errors or exposing reporter emails.

#### Task 2.2: John Kylle (Backend Lead)
- **Task:** `FileUploadService` and `HazardsController`.
- **Files to touch:** `Services/FileUploadService.cs`, `Controllers/HazardsController.cs`.
- **What to do:**
  1. Implement `FileUploadService.SavePhotoAsync(IFormFile file)`:
     - Validate allowed extensions: `.jpg`, `.jpeg`, `.png`, `.webp`.
     - Validate maximum file size: `<= 5 MB`.
     - Generate unique filename using `Guid.NewGuid()` and save into `wwwroot/uploads`.
  2. Implement `HazardsController`:
     - `[Authorize]` on `GET/POST Create`, `MyReports`, `Withdraw`.
     - `GET Details(int id)`: public-safe view model.
     - `POST Withdraw(int id)`: calls `HazardService.WithdrawHazardAsync`.
- **Definition of Done:** Non-image uploads are rejected with validation errors; valid images save to `wwwroot/uploads` with GUID names.

#### Task 2.3: John Lorenz (Frontend & UI/UX)
- **Task:** Razor views for Hazard Details and Public Hazard List.
- **Files to touch:** `Views/Hazards/Details.cshtml`, `Views/Home/List.cshtml`.
- **What to do:**
  1. Build `Hazards/Details.cshtml`: responsive photo card, severity badge (color + text), hazard type, location note, description, status badge. Display reporter as *"Reported by a resident"*.
  2. Build `Home/List.cshtml`: filter controls (dropdowns for Type, Severity, Status), search box, responsive cards/table, pagination controls.
- **Definition of Done:** Details view looks polished on mobile; list filters refresh results correctly.

#### Task 2.4: Louis Martin (Frontend & QA)
- **Task:** Create Hazard form with photo preview and My Reports page.
- **Files to touch:** `Views/Hazards/Create.cshtml`, `Views/Hazards/MyReports.cshtml`.
- **What to do:**
  1. Build `Hazards/Create.cshtml` with safety reminder banner, type/severity dropdowns, manual coordinate inputs (map pin picker added in Sprint 3), and client-side photo preview.
  2. Build `Hazards/MyReports.cshtml`: displays table/cards of the logged-in citizen's reports with status badges and a "Withdraw" button with modal confirmation for `Reported` items.
- **Definition of Done:** Selecting an image immediately displays a preview thumbnail; withdrawing a report prompts for confirmation.

---

## Sprint 3: Interactive Map & Duplicate Prevention (~20 m)

**Goal:** Verified hazards appear on a live Leaflet.js map; reporters pick pin locations; submissions within ~20m trigger duplicate detection with an override option.

| Owner | Task Summary | Deliverable |
| :--- | :--- | :--- |
| **Kylle** | Implement `GeoHelper.cs` (Haversine) and duplicate check in `HazardService` | Server-side duplicate detection logic |
| **Rc Fritz** | Build public-safe `/Home/MapPins` JSON endpoint | Optimized JSON API for map markers |
| **Lorenz** | Build `Home/Index.cshtml` Leaflet.js map centered on PUP-Manila | Interactive public map with colored pins and popups |
| **Louis** | Add Leaflet pin picker and duplicate warning banner to `Hazards/Create` | Click-to-place map pin and duplicate alert UI |

### Sprint 3 Detailed Task Cards

#### Task 3.1: John Kylle (Backend Lead)
- **Task:** Haversine distance calculator and duplicate check.
- **Files to touch:** `Services/GeoHelper.cs`, `Services/HazardService.cs`.
- **What to do:**
  1. Create `GeoHelper.DistanceMeters(lat1, lon1, lat2, lon2)` using standard Haversine formula returning double.
  2. In `HazardService`, implement `FindNearbyDuplicateAsync(hazardType, lat, lng, radiusMeters = 20)`:
     - Query open hazards (`Reported`, `Verified`, `Forwarded`) of the same `HazardType`.
     - Return the closest open hazard if within 20 meters; otherwise null.
  3. In `HazardsController.Create` [POST]:
     - If nearby duplicate found and `model.ConfirmDuplicateOverride == false`, redisplay form with duplicate warning and link to existing report.
- **Definition of Done:** Submitting a report 10 meters from an existing open pothole halts submission and displays duplicate warning.

#### Task 3.2: Rc Fritz (Backend & Database)
- **Task:** Public-safe Map Pins JSON endpoint.
- **Files to touch:** `ViewModels/HazardMapPinDto.cs`, `Controllers/HomeController.cs`.
- **What to do:**
  1. Create `HazardMapPinDto`: `Id`, `Latitude`, `Longitude`, `HazardType`, `Severity`, `Status`, `PhotoPath`, `LocationNote`. Strictly omit user IDs and emails.
  2. Implement `GET /Home/MapPins`:
     - Query hazards where `Status` is `Verified` or `Forwarded` (include `Reported` only if requester is authenticated and passes toggle parameter).
     - Return `Json(pins)`.
- **Definition of Done:** Endpoint returns valid JSON with status 200; sensitive user data is absent.

#### Task 3.3: John Lorenz (Frontend & UI/UX)
- **Task:** Public Leaflet.js interactive map.
- **Files to touch:** `Views/Home/Index.cshtml`, `wwwroot/js/map-viewer.js`.
- **What to do:**
  1. Embed Leaflet.js and OpenStreetMap tiles centered on PUP-Manila (`14.5979, 121.0108`, zoom 16).
  2. Fetch `/Home/MapPins` on load and render markers with distinct colors by severity (`Critical`: Red, `High`: Orange, `Medium`: Yellow, `Low`: Blue).
  3. Clicking a marker displays a popup with photo thumbnail, type, severity, and link to `/Hazards/Details/{id}`.
- **Definition of Done:** Map loads smoothly, pan/zoom works, and clicking markers opens populated popups.

#### Task 3.4: Louis Martin (Frontend & QA)
- **Task:** Coordinate pin picker and duplicate alert banner on Create view.
- **Files to touch:** `Views/Hazards/Create.cshtml`, `wwwroot/js/map-picker.js`.
- **What to do:**
  1. Embed small Leaflet map inside `Hazards/Create.cshtml` allowing users to click or drag a marker to select coordinates (automatically populating `Latitude` and `Longitude` hidden fields).
  2. Render warning alert when server returns duplicate detection: *"A similar report was found ~15m away."* with a button *"View Existing Report"* and a checkbox *"Confirm this is a separate issue (Submit Anyway)"* binding to `ConfirmDuplicateOverride`.
- **Definition of Done:** Clicking map updates coordinate inputs; checking override permits form submission.

---

## Sprint 4: Community Verification, History & Countdown

**Goal:** Citizens confirm reports ("I see this too"); 3 confirmations auto-verify the hazard; repair countdown and status audit timeline display on Details page.

| Owner | Task Summary | Deliverable |
| :--- | :--- | :--- |
| **Kylle** | Implement `ConfirmAsync` in `HazardService` with auto-verification trigger | 3-confirm auto-verify business logic |
| **Rc Fritz** | Atomic `StatusHistory` recording on all status transitions | Reliable audit trail persistence |
| **Lorenz** | Add countdown badge, overdue alert, and `StatusHistory` timeline to Details | Visual countdown and history UI |
| **Louis** | Add "I see this too" button and unverified hazard toggle | Confirmation UI and map filter toggle |

### Sprint 4 Detailed Task Cards

#### Task 4.1: John Kylle (Backend Lead)
- **Task:** Confirmation logic and auto-verification at 3 votes.
- **Files to touch:** `Services/HazardService.cs`, `Controllers/HazardsController.cs`.
- **What to do:**
  1. Implement `HazardService.ConfirmAsync(int hazardId, string userId)`:
     - Check: User cannot confirm their own hazard (`ReporterId == userId`).
     - Check: User cannot confirm more than once (check `Confirmation` table).
     - Insert `Confirmation` record; increment `Hazard.ConfirmationCount`.
     - If `Status == Reported` and `ConfirmationCount >= 3`:
       - Transition `Status = Verified`.
       - Set `VerifiedAt = DateTime.UtcNow`.
       - Compute `DueAt`: Critical (3 days), High (7 days), Medium (14 days), Low (30 days).
       - Create `StatusHistory` record (`ChangedById = null, Note = "Auto-verified by community confirmations"`).
  2. Add `POST /Hazards/Confirm/{id}` endpoint in `HazardsController`.
- **Definition of Done:** 3 confirmations automatically change status to `Verified` and populate `VerifiedAt` and `DueAt`.

#### Task 4.2: Rc Fritz (Backend & Database)
- **Task:** Standardize atomic `StatusHistory` logging across all status changes.
- **Files to touch:** `Services/HazardService.cs`.
- **What to do:**
  1. Create helper method `RecordStatusTransitionAsync(ApplicationDbContext context, int hazardId, HazardStatus fromStatus, HazardStatus toStatus, string? changedById, string? note)`.
  2. Verify that whenever `Hazard.Status` changes (Create, Auto-verify, Admin actions), a `StatusHistory` record is inserted inside the same database transaction/context save.
- **Definition of Done:** Querying `StatusHistory` displays a complete chronological trail from `Reported` to current status.

#### Task 4.3: John Lorenz (Frontend & UI/UX)
- **Task:** Repair countdown banner and `StatusHistory` timeline UI.
- **Files to touch:** `Views/Hazards/Details.cshtml`, `wwwroot/css/timeline.css`.
- **What to do:**
  1. On `Hazards/Details.cshtml`, display countdown widget if `Status` is `Verified` or `Forwarded`:
     - If `DateTime.UtcNow <= DueAt`: display remaining days/hours in a green/yellow badge.
     - If `DateTime.UtcNow > DueAt`: display bold red **OVERDUE** badge.
     - If `Status == Repaired`: display green **Repaired** badge with completion date.
  2. Style vertical timeline showing `StatusHistory` steps with dates and notes.
- **Definition of Done:** Overdue hazards clearly display overdue badge; timeline renders history entries accurately.

#### Task 4.4: Louis Martin (Frontend & QA)
- **Task:** "I see this too" button and Unverified hazards toggle.
- **Files to touch:** `Views/Hazards/Details.cshtml`, `Views/Home/Index.cshtml`, `Views/Home/List.cshtml`.
- **What to do:**
  1. Add "I see this too" button to `Hazards/Details.cshtml`:
     - Disabled if visitor is not logged in, if viewer is the reporter, or if already confirmed.
     - Shows current confirmation counter (e.g. `2 / 3 confirmations`).
  2. Add a toggle switch *"Show Unverified Reports"* on public map and list views (visible only to authenticated Citizens).
- **Definition of Done:** Clicking confirm increments counter; trying to confirm again is blocked.

---

## Sprint 5: In-App Notifications

**Goal:** Citizens save up to 3 alert areas (100m–1000m radius); verified Critical hazards automatically dispatch in-app notifications to nearby subscribers.

| Owner | Task Summary | Deliverable |
| :--- | :--- | :--- |
| **Rc Fritz** | Subscriptions and Notifications persistence + unread count query | DB queries and constraints for notifications |
| **Kylle** | Implement `NotificationService` radius matching and dispatch | Radius notification generator on Critical verify |
| **Lorenz** | Unread notification badge in navbar + styled inbox cards | Navbar indicator and inbox card styling |
| **Louis** | Build `Alerts/Index.cshtml` (alert pin manager + notification inbox) | Complete My Alerts page with radius slider |

### Sprint 5 Detailed Task Cards

#### Task 5.1: Rc Fritz (Backend & Database)
- **Task:** Alert subscriptions and notifications database queries.
- **Files to touch:** `ViewModels/AlertSubscriptionViewModel.cs`, `Services/NotificationService.cs`.
- **What to do:**
  1. Create `AlertSubscriptionViewModel`: `Label`, `Latitude`, `Longitude`, `RadiusMeters` (100–1000).
  2. Implement data methods in `NotificationService`:
     - `GetUserSubscriptionsAsync(userId)`: returns user's active pins (max 3).
     - `SaveSubscriptionAsync(subscription)`: validates user has < 3 pins before saving.
     - `DeleteSubscriptionAsync(id, userId)`: deletes subscription with ownership verification.
     - `GetUserNotificationsAsync(userId)`: returns notifications ordered by date descending.
     - `GetUnreadCountAsync(userId)`: returns `Count(n => n.UserId == userId && !n.IsRead)`.
     - `MarkAsReadAsync(notificationId, userId)`: sets `IsRead = true`.
- **Definition of Done:** Attempting to create a 4th alert pin is rejected with an error.

#### Task 5.2: John Kylle (Backend Lead)
- **Task:** Automated notification dispatch on Critical verification.
- **Files to touch:** `Services/NotificationService.cs`, `Services/HazardService.cs`, `Controllers/AlertsController.cs`.
- **What to do:**
  1. Implement `NotificationService.DispatchCriticalHazardAlertsAsync(Hazard hazard)`:
     - Run only if `hazard.Severity == HazardSeverity.Critical`.
     - Query all active `AlertSubscription` records where user is not the reporter.
     - For each subscription where `GeoHelper.DistanceMeters(hazard, sub) <= sub.RadiusMeters`:
       - Check unique index: ensure notification does not already exist for `(HazardId, UserId)`.
       - Insert `AlertNotification`: message = *"Critical Hazard Verified within {distance}m: {Type}"*.
  2. Trigger this method in `HazardService` whenever a Critical hazard transitions to `Verified`.
  3. Create `AlertsController` with actions: `Index`, `CreatePin`, `DeletePin`, `MarkAsRead`, `UnreadCount`.
- **Definition of Done:** Verifying a Critical hazard near a saved pin creates an unread notification for that user.

#### Task 5.3: John Lorenz (Frontend & UI/UX)
- **Task:** Navbar unread badge and notification inbox UI.
- **Files to touch:** `Views/Shared/_Layout.cshtml`, `Views/Alerts/Index.cshtml`, `wwwroot/js/notifications.js`.
- **What to do:**
  1. In `_Layout.cshtml`, add notification badge next to "My Alerts" link that displays unread count if `count > 0`.
  2. Style notification items on `Alerts/Index.cshtml`: highlight unread items with a subtle background; display relative timestamp and clickable link to `/Hazards/Details/{id}`.
- **Definition of Done:** Unread badge displays correct count; clicking "Mark as Read" clears highlight and updates badge.

#### Task 5.4: Louis Martin (Frontend & QA)
- **Task:** Alert pin configuration UI with radius slider and interactive map.
- **Files to touch:** `Views/Alerts/Index.cshtml`, `wwwroot/js/alert-pins.js`.
- **What to do:**
  1. Build pin manager on `Alerts/Index.cshtml`:
     - Leaflet map where user clicks to set an alert center.
     - HTML range slider for radius (`100m` to `1000m`, step `50m`) that dynamically draws a circle on the map showing the coverage radius.
     - Text field for Label (e.g. *"Home"*, *"Office"*, *"PUP Campus"*).
  2. Display list of current pins (e.g. `2 / 3 slots used`) with a Delete button.
- **Definition of Done:** Moving radius slider dynamically resizes circle on map; submitting saves pin and refreshes list.

---

## Sprint 6: Admin Dashboard, QA & Demo Polish

**Goal:** Admin dashboard with real-time KPIs, status workflows (Approve, Reject, Forward, Repaired), full QA matrix test execution, and demo readiness.

| Owner | Task Summary | Deliverable |
| :--- | :--- | :--- |
| **Rc Fritz** | `AdminController` KPIs, data queries, and Notification Log | Working Admin backend queries and view models |
| **Kylle** | Admin status actions, transition guards, and role security audit | Secure status transition endpoints |
| **Lorenz** | `Admin/Dashboard.cshtml` UI, modals, responsive styling | Clean, demo-ready Admin dashboard |
| **Louis** | Execute full QA test matrix, verify edge cases, demo run | QA test report & verified bug fixes |

### Sprint 6 Detailed Task Cards

#### Task 6.1: Rc Fritz (Backend & Database)
- **Task:** Admin KPIs and Notification Audit Log query.
- **Files to touch:** `ViewModels/AdminDashboardViewModel.cs`, `Controllers/AdminController.cs`.
- **What to do:**
  1. Create `AdminDashboardViewModel` containing:
     - KPI counters: `TotalReported`, `TotalVerified`, `TotalForwarded`, `TotalOverdue`, `TotalRepaired`.
     - Filterable list of all hazards.
  2. Implement KPI queries:
     - `TotalOverdue`: `Count(h => (h.Status == Verified || h.Status == Forwarded) && h.DueAt < DateTime.UtcNow)`.
  3. Create query for Admin Notification Log showing all dispatched in-app alerts with timestamps.
- **Definition of Done:** KPI counts match actual database counts exactly.

#### Task 6.2: John Kylle (Backend Lead)
- **Task:** Admin workflow actions, transition guards, and role authorization.
- **Files to touch:** `Controllers/AdminController.cs`, `Services/HazardService.cs`.
- **What to do:**
  1. Secure `AdminController` with `[Authorize(Roles = "Admin")]`.
  2. Implement Admin actions:
     - `Approve(id)`: transitions `Reported -> Verified`, sets `VerifiedAt`/`DueAt`, records `StatusHistory`.
     - `Reject(id, reason)`: requires non-empty reason, transitions to `Rejected`, records `StatusHistory`.
     - `Forward(id, office)`: validates office is one of (`Barangay Hall`, `City Engineering Office`, `DPWH`), transitions to `Forwarded`, records `StatusHistory`.
     - `MarkRepaired(id, note)`: transitions to `Repaired`, sets `RepairedAt = UtcNow`, records `StatusHistory`.
  3. Guard transitions: prevent illegal state changes (e.g., cannot reject a `Repaired` hazard).
- **Definition of Done:** Non-admin users visiting `/Admin` receive `403 Forbidden`; all admin status updates record `StatusHistory`.

#### Task 6.3: John Lorenz (Frontend & UI/UX)
- **Task:** Admin Dashboard UI and Action Modals.
- **Files to touch:** `Views/Admin/Dashboard.cshtml`, `Views/Admin/Notifications.cshtml`.
- **What to do:**
  1. Build KPI cards on top of dashboard with colored counters (Reported, Verified, Forwarded, Overdue, Repaired).
  2. Build management table with action buttons opening Bootstrap modals:
     - *Reject Modal:* requires reason text area.
     - *Forward Modal:* dropdown with the 3 offices.
     - *Mark Repaired Modal:* completion note input.
  3. Polish mobile responsive layout, empty states, and error alerts.
- **Definition of Done:** Admin actions trigger modals; table updates cleanly after status change.

#### Task 6.4: Louis Martin (Frontend & QA)
- **Task:** QA test matrix execution and demo presentation preparation.
- **Files to touch:** `docs/qa_test_matrix.md`, `docs/demo_script.md`.
- **What to do:**
  1. Execute all test cases in `qa_test_matrix.md` covering:
     - Role access: Visitor vs Citizen vs Admin.
     - File uploads: invalid extension rejection, <= 5 MB limit.
     - Duplicate warning within ~20m and override submission.
     - Auto-verification at exactly 3 confirmations.
     - Critical notification dispatch to saved pins within radius.
     - Overdue countdown calculation.
  2. Log any bugs found, verify fixes with Kylle and Rc.
  3. Prepare demo script with seeded accounts and realistic walkthrough scenario.
- **Definition of Done:** 100% of acceptance criteria pass; zero unhandled exceptions during demo walkthrough.
