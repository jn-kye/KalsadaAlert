# Sprint Plan

Incremental 6-sprint build plan. Each sprint produces a working vertical slice of the application before moving to the next layer.

## Roadmap

```text
Sprints/
├── Sprint 1/                        # Setup, Identity auth, EF Core schema, base layout
├── Sprint 2/                        # Centralized report system (CRUD, uploads, list/filters)
├── Sprint 3/                        # Leaflet.js map integration + ~20m duplicate warning
├── Sprint 4/                        # Community verification ("I see this too"), history, countdown
├── Sprint 5/                        # In-app notifications (alert pins, radius match, inbox)
└── Sprint 6/                        # Staff/Admin dashboard, QA test matrix, demo polish
```

## Sprint 1 — Setup, Auth & Database

Goal: Everyone can clone, run the app locally, register/log in with roles, and view the base layout.

| Owner | Task | Deliverable | Status |
| :--- | :--- | :--- | :--- |
| Kylle | Scaffold ASP.NET Core MVC + Identity (`Citizen`, `Admin`) | Runnable MVC solution with role auth | Todo |
| Rc Fritz | Create `ApplicationUser`, 5 entities, `Enums.cs`, `DbContext`, initial migration, `DbSeeder` | Migrated DB with seeded accounts & sample data | Todo |
| Lorenz | Build `_Layout.cshtml` (role-aware navbar) and Bootstrap 5 theme | Base responsive layout | Todo |
| Louis | Add Data Privacy consent checkbox & optional `DisplayName` to Register; draft QA checklist | Updated Register view + QA checklist | Todo |

## Sprint 2 — Centralized Report System

Goal: Citizens can submit hazards with photos, browse/filter/search the centralized list, and manage their own reports.

| Owner | Task | Deliverable | Status |
| :--- | :--- | :--- | :--- |
| Kylle | Build `FileUploadService` (JPG/PNG/WEBP, <= 5 MB, GUID) and `HazardsController` CRUD | Working report create/details/edit/withdraw endpoints | Todo |
| Rc Fritz | Wire `Hazard` persistence, initial `StatusHistory` insert, and public-safe list/filter/pagination queries | Repository/DbContext queries hiding reporter email | Todo |
| Lorenz | Build `Hazards/Details` and `Home/List` Razor views with color + text severity badges | Styled details & list views | Todo |
| Louis | Build `Hazards/Create` (safety reminder + photo preview), `Hazards/MyReports`, and list filter UI | Interactive report & list forms | Todo |

## Sprint 3 — Interactive Map & Duplicate Warning

Goal: Verified hazards appear on a live Leaflet.js map, reporters drop pins on the map, and ~20 m duplicates trigger a warning.

| Owner | Task | Deliverable | Status |
| :--- | :--- | :--- | :--- |
| Kylle | Implement `GeoHelper` (C# Haversine) and ~20 m same-type open-hazard check in `HazardService` | Server-side duplicate detection | Todo |
| Rc Fritz | Add public-safe `/Home/MapPins` JSON endpoint excluding reporter personal info | Public map pins JSON API | Todo |
| Lorenz | Build `Home/Index` Leaflet.js map centered on PUP-Manila with severity markers and popups | Live interactive public map | Todo |
| Louis | Add clickable/draggable Leaflet pin picker (plus optional GPS) and ~20 m warning banner to `Hazards/Create` | Map pin picker + duplicate warning UI | Todo |

## Sprint 4 — Community Verification, History & Countdown

Goal: Citizens confirm hazards ("I see this too"), hazards auto-verify at 3 confirmations, and verified hazards display a countdown and status timeline.

| Owner | Task | Deliverable | Status |
| :--- | :--- | :--- | :--- |
| Kylle | Implement `HazardService.ConfirmAsync` (block self/double confirm, auto-verify at 3, set `VerifiedAt`/`DueAt`) | Confirmation & auto-verify service | Todo |
| Rc Fritz | Enforce unique `(HazardId, UserId)` and wire append-only `StatusHistory` logging on all transitions | Atomic status + history persistence | Todo |
| Lorenz | Add Repair Countdown / Overdue badge and `StatusHistory` timeline to `Hazards/Details` | Countdown & timeline UI | Todo |
| Louis | Add "I see this too" button and logged-in Citizen toggle for Unverified (`Reported`) hazards | Confirmation & unverified toggle UI | Todo |

## Sprint 5 — In-App Notifications

Goal: Citizens save up to 3 alert areas and automatically receive cost-free In-App Notifications when a Critical hazard is verified nearby.

| Owner | Task | Deliverable | Status |
| :--- | :--- | :--- | :--- |
| Kylle | Build `NotificationService` (radius match on `Reported -> Verified` for `Critical`) and `AlertsController` | Automated notification dispatch & pin endpoints | Todo |
| Rc Fritz | Wire `AlertSubscription` and `AlertNotification` persistence, unique `(HazardId, UserId)`, and unread count query | Notification DB queries & constraints | Todo |
| Lorenz | Add navbar unread notification badge and style inbox notification cards | Unread badge & inbox card UI | Todo |
| Louis | Build `Alerts/Index` (pin picker, `100 m-1000 m` radius slider, pin list, inbox + mark-as-read) | Complete My Alerts page | Todo |

## Sprint 6 — Admin Dashboard, QA & Demo Polish

Goal: Unified Staff/Admin workflow works end-to-end and all Must requirements pass QA testing.

| Owner | Task | Deliverable | Status |
| :--- | :--- | :--- | :--- |
| Rc Fritz | Build `AdminController` KPIs (`Reported`, `Verified`, `Forwarded`, `Overdue`, `Repaired`), status actions, and Notification Log query | Working Admin backend & KPIs | Todo |
| Kylle | Audit transition guards, `[Authorize(Roles="Admin")]`, ownership checks, and run integration tests | Verified security & status integrity | Todo |
| Lorenz | Polish `Admin/Dashboard`, `Admin/Notifications`, mobile layouts, and empty/error states | Demo-ready Admin & responsive UI | Todo |
| Louis | Execute full QA test matrix, verify bug fixes, and finalize demo script | Completed QA report & demo flow | Todo |

## Definition of Done

- `dotnet build` passes with zero EF Core migration conflicts.
- Desktop and mobile viewports verified.
- No reporter email exposed in public HTML or JSON.
- Every status transition is recorded in `StatusHistory`.
