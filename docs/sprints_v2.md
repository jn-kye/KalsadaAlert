# Sprint Plan

Six sprints. Each sprint ends with a working, testable slice of the app.

## Team Rules

1. Only Rc runs `dotnet ef migrations add`. Others pull and run `dotnet ef database update`.
2. ViewModels are committed before the related controller and view work starts.
3. Do not start a sprint until the previous sprint's "Done when" passes on `main`.
4. Kylle registers every new service in `Program.cs`.
5. `Overdue` is not a status. It is computed: `Status is Verified or Forwarded` and `UtcNow > DueAt`.

## File Ownership

| Owner | Role | Folders |
| :--- | :--- | :--- |
| Kylle | Backend Lead | `Controllers/`, `Services/` (core logic), `Program.cs` |
| Rc | Backend and Database | `Data/`, `Models/`, `ViewModels/`, service query methods |
| Lorenz | Frontend and UI | `Views/Home/`, `Views/Shared/`, `Views/Admin/`, CSS |
| Louis | Frontend and QA | `Views/Hazards/`, `Views/Alerts/`, pin-picker JS, QA docs |

## Overview

| Sprint | Focus | Result |
| :--- | :--- | :--- |
| 1 | Setup, auth, database | Run app, register and log in, schema seeded |
| 2 | Report system | Submit report with photo, list, details, my reports |
| 3 | Map and duplicates | Map pins, pin picker, ~20 m duplicate warning |
| 4 | Verification | "I see this too", auto-verify at 3, countdown, timeline |
| 5 | Notifications | Alert pins, Critical alerts, unread badge, inbox |
| 6 | Admin and QA | Dashboard, status actions, QA, demo |

---

## Sprint 1: Setup, Auth and Database

Goal: everyone can clone and run the app, register and log in with roles, and see the base layout.

| Owner | Task | Files | Done when |
| :--- | :--- | :--- | :--- |
| Kylle | Scaffold MVC with Identity, push to `main` first | `Program.cs`, `.csproj`, `appsettings.json` | `dotnet run` starts without errors |
| Rc | Models, DbContext, initial migration, seeder | `Models/`, `Data/`, `Migrations/` | `dotnet ef database update` succeeds and seed data exists |
| Lorenz | Layout and role-aware navbar | `Views/Shared/_Layout.cshtml`, `site.css` | Navbar works on desktop and mobile |
| Louis | Register consent and DisplayName, QA checklist | `Register.cshtml`, `docs/qa_test_matrix.md` | Register fails without consent |

Steps:

- Kylle: create the MVC project with Identity, set login and access-denied paths, ignore `bin/`, `obj/`, secrets and `wwwroot/uploads/*`, agree on one .NET SDK version.
- Rc: pull Kylle's scaffold first. Create `ApplicationUser` (`DisplayName`, `ConsentAt`, `CreatedAt`), `Enums.cs`, and the five entities. In `OnModelCreating` add unique `(HazardId, UserId)` on `Confirmation` and `AlertNotification`, an index on `Hazard (Status, Severity, HazardType, CreatedAt)`, and `Restrict` delete on `Hazard`, `StatusHistory`, `AlertNotification`. Seed roles, `admin@kalsadaalert.local`, `citizen1..3@kalsadaalert.local`, and 6 to 8 hazards near PUP-Manila (14.5979, 121.0108) including one overdue Critical.
- Lorenz: Visitors see Login and Register. Citizens see Report Hazard, My Reports, My Alerts, Logout. Admins see Dashboard and Logout. Leave a placeholder for the unread badge.
- Louis: add optional `DisplayName` and a required consent checkbox. Draft QA cases for auth, validation and role redirects.

---

## Sprint 2: Report System

Goal: citizens submit reports with photos, browse and filter the list, and manage their own reports.

| Owner | Task | Files | Done when |
| :--- | :--- | :--- | :--- |
| Rc | ViewModels and hazard queries | `ViewModels/`, `Services/HazardService.cs` | Queries run and never expose reporter email |
| Kylle | Upload service and hazards controller | `FileUploadService.cs`, `HazardsController.cs` | Invalid files rejected, valid files saved with GUID names |
| Lorenz | Details and list views | `Hazards/Details.cshtml`, `Home/List.cshtml` | Filters and pagination work, details readable on mobile |
| Louis | Create form and My Reports | `Hazards/Create.cshtml`, `Hazards/MyReports.cshtml` | Photo preview shows, withdraw asks for confirmation |

Steps:

- Rc: create `HazardCreateViewModel` (type, severity, latitude, longitude, note, description, `Photo`, `ConfirmDuplicateOverride`) and `HazardDetailsViewModel`. In `HazardService` add `CreateHazardAsync` (also inserts the first `StatusHistory`), `GetPagedHazardsAsync` (type, severity, status, landmark search, paging), `GetCitizenReportsAsync`, and `WithdrawHazardAsync` (owner only, `Reported` with 0 confirmations, sets `Rejected` with note "Withdrawn by reporter").
- Kylle: `SavePhotoAsync` allows `.jpg .jpeg .png .webp`, max 5 MB, GUID filename in `wwwroot/uploads`. Controller actions `Create`, `Details`, `MyReports`, `Withdraw`, with `[Authorize]` and anti-forgery on POST.
- Lorenz: details page with photo, severity badge (color and text), status, and "Reported by a resident". List page with filters, search and pagination.
- Louis: create form with safety reminder, dropdowns, coordinate inputs and photo preview. My Reports with status badges and a Withdraw button.

---

## Sprint 3: Map and Duplicate Warning

Goal: hazards appear on a Leaflet map, reporters pick a pin, and same-type reports within ~20 m trigger a warning.

| Owner | Task | Files | Done when |
| :--- | :--- | :--- | :--- |
| Kylle | Haversine helper and duplicate check | `GeoHelper.cs`, `HazardService.cs`, `HazardsController.cs` | Report 10 m from an open same-type hazard shows warning |
| Rc | Map pins endpoint | `HazardMapPinDto.cs`, `HomeController.cs` | `/Home/MapPins` returns JSON with no personal data |
| Lorenz | Public map | `Home/Index.cshtml`, `map-viewer.js` | Pins show by severity color and popups link to details |
| Louis | Pin picker and warning banner | `Hazards/Create.cshtml`, `map-picker.js` | Map click fills coordinates, override checkbox allows submit |

Steps:

- Kylle: `DistanceMeters(lat1, lon1, lat2, lon2)` returns meters. `FindNearbyDuplicateAsync(type, lat, lng, 20)` checks `Reported`, `Verified`, `Forwarded` of the same type. If found and `ConfirmDuplicateOverride` is false, return the form with the warning.
- Rc: DTO has `Id`, coordinates, type, severity, status, `PhotoPath`, `LocationNote`. Return `Verified` and `Forwarded` always; include `Reported` only for logged-in users who request it. Never return `Rejected`.
- Lorenz: map centered on PUP-Manila, zoom 16. Colors: Critical red, High orange, Medium yellow, Low blue.
- Louis: draggable marker that writes hidden `Latitude` and `Longitude`. Warning banner with a link to the existing report and a "submit anyway" checkbox.

---

## Sprint 4: Verification, History and Countdown

Goal: citizens confirm hazards, three confirmations auto-verify, and details show countdown and timeline.

| Owner | Task | Files | Done when |
| :--- | :--- | :--- | :--- |
| Kylle | Confirm and auto-verify | `HazardService.cs`, `HazardsController.cs` | Third confirmation sets `Verified`, `VerifiedAt`, `DueAt` |
| Rc | Shared status history helper | `HazardService.cs` | Every status change writes one `StatusHistory` row |
| Lorenz | Countdown and timeline | `Hazards/Details.cshtml`, `timeline.css` | Overdue badge shows, timeline lists all changes |
| Louis | Confirm button and unverified toggle | `Hazards/Details.cshtml`, `Home/Index.cshtml`, `Home/List.cshtml` | Count updates, repeat confirm blocked |

Steps:

- Kylle: `ConfirmAsync(hazardId, userId)` blocks self-confirm and double confirm, inserts `Confirmation`, increments `ConfirmationCount`. At 3 on a `Reported` hazard: set `Verified`, `VerifiedAt = UtcNow`, `DueAt` by severity (Critical 3, High 7, Medium 14, Low 30 days), write history with `ChangedById = null`. Add `POST /Hazards/Confirm/{id}`.
- Rc: `RecordStatusTransitionAsync(hazardId, from, to, changedById, note)` saved in the same `SaveChanges` as the status change.
- Lorenz: countdown for `Verified` and `Forwarded` (remaining time, or red OVERDUE), repaired date for `Repaired`, vertical timeline.
- Louis: "I see this too" disabled for visitors, the reporter, and prior confirmers; show "n / 3 confirmations". Add "Show Unverified Reports" toggle for logged-in citizens.

---

## Sprint 5: In-App Notifications

Goal: citizens save up to 3 alert areas and are notified when a nearby Critical hazard is verified.

| Owner | Task | Files | Done when |
| :--- | :--- | :--- | :--- |
| Rc | Subscription and notification queries | `AlertSubscriptionViewModel.cs`, `NotificationService.cs` | Fourth pin is rejected, unread count correct |
| Kylle | Dispatch and alerts controller | `NotificationService.cs`, `HazardService.cs`, `AlertsController.cs` | Verifying a nearby Critical hazard creates one notification |
| Lorenz | Unread badge and inbox styling | `_Layout.cshtml`, `Alerts/Index.cshtml`, `notifications.js` | Badge matches unread count, mark-as-read updates it |
| Louis | Alert pin manager | `Alerts/Index.cshtml`, `alert-pins.js` | Slider resizes map circle, saved pin appears in list |

Steps:

- Rc: view model (`Label`, `Latitude`, `Longitude`, `RadiusMeters` 100 to 1000). Methods: get subscriptions, save (max 3 per user), delete (owner only), get notifications, `GetUnreadCountAsync`, `MarkAsReadAsync` (owner only).
- Kylle: `DispatchCriticalHazardAlertsAsync(hazard)` runs only for Critical on `Reported` to `Verified`. For each active subscription within `RadiusMeters` (skip the reporter), insert one `AlertNotification` unless one exists. Controller actions: `Index`, `CreatePin`, `DeletePin`, `MarkAsRead`, `UnreadCount`.
- Lorenz: badge beside "My Alerts" when count is above 0, highlighted unread cards, link to hazard details.
- Louis: map click sets the center, slider 100 to 1000 m (step 50) draws a circle, label field, "n / 3 slots used", delete button.

---

## Sprint 6: Admin, QA and Demo

Goal: admin workflow works end to end and all Must requirements pass QA.

| Owner | Task | Files | Done when |
| :--- | :--- | :--- | :--- |
| Rc | KPIs and notification log | `AdminDashboardViewModel.cs`, `AdminController.cs` | KPI counts match the database |
| Kylle | Status actions, guards, security audit | `AdminController.cs`, `HazardService.cs` | Citizens get 403 on `/Admin`, illegal transitions blocked |
| Lorenz | Dashboard UI and modals | `Admin/Dashboard.cshtml`, `Admin/Notifications.cshtml` | Actions open modals, table refreshes, mobile layout works |
| Louis | QA run and demo script | `docs/qa_test_matrix.md`, `docs/demo_script.md` | All acceptance criteria pass, demo runs without errors |

Steps:

- Rc: KPIs for Reported, Verified, Forwarded, Overdue, Repaired. Overdue uses the computed rule. Query for the notification log.
- Kylle: `[Authorize(Roles = "Admin")]`. Actions: `Approve`, `Reject` (reason required), `Forward` (Barangay Hall, City Engineering Office, DPWH), `MarkRepaired` (date and note). Each writes `StatusHistory`. Block illegal moves such as rejecting a `Repaired` hazard.
- Lorenz: KPI cards, hazard table, Reject, Forward and Repaired modals, empty and error states.
- Louis: test roles, uploads, duplicate warning and override, auto-verify at 3, Critical notifications, overdue countdown. Log bugs and verify fixes. Write the demo script with seeded accounts.

---

## Definition of Done

- `dotnet build` passes with no migration conflicts.
- Desktop and mobile viewports checked.
- No reporter email in public HTML or JSON.
- Every status transition is recorded in `StatusHistory`.
