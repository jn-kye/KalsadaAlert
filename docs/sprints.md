# Sprint Plan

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
- [ ] **Kylle:** Scaffold ASP.NET Core MVC + ASP.NET Core Identity (`Citizen`, `Admin`).
- [ ] **Rc Fritz:** Implement `ApplicationUser`, 5 models, `Enums.cs`, `ApplicationDbContext` constraints, initial migration, `DbSeeder`.
- [ ] **Lorenz:** Build `_Layout.cshtml` (role-aware navbar) and Bootstrap 5 theme.
- [ ] **Louis:** Add Data Privacy consent checkbox + optional `DisplayName` to Register; prepare QA checklist.

## Sprint 2 — Centralized Report System
- [ ] **Kylle:** Build `FileUploadService` and `HazardsController` (`Create`, `Details`, `MyReports`, `Edit`, `Withdraw`).
- [ ] **Rc Fritz:** Wire `Hazard` CRUD, initial `StatusHistory` insert, and public-safe list/search/filter/pagination queries.
- [ ] **Lorenz:** Build `Hazards/Details` and `Home/List` views with color + text severity badges.
- [ ] **Louis:** Build `Hazards/Create` (safety reminder + photo preview), `Hazards/MyReports`, and list filter UI.

## Sprint 3 — Map & Duplicate Warning
- [ ] **Kylle:** Implement `GeoHelper` (Haversine) and ~20 m same-type open-hazard check in `HazardService`.
- [ ] **Rc Fritz:** Add public-safe `/Home/MapPins` JSON endpoint (no reporter email).
- [ ] **Lorenz:** Build `Home/Index` Leaflet.js map centered on PUP-Manila with severity markers and popups.
- [ ] **Louis:** Add Leaflet pin picker (plus optional GPS) and ~20 m nearby-hazard warning banner to `Hazards/Create`.

## Sprint 4 — Community Verification, History & Countdown
- [ ] **Kylle:** Implement `HazardService.ConfirmAsync` (block self/double confirm, auto-verify at 3, set `VerifiedAt`/`DueAt`).
- [ ] **Rc Fritz:** Enforce unique `(HazardId, UserId)` and wire append-only `StatusHistory` logging on all transitions.
- [ ] **Lorenz:** Add Repair Countdown / Overdue badge and Status History timeline to `Hazards/Details`.
- [ ] **Louis:** Add "I see this too" button and logged-in Citizen toggle for Unverified (`Reported`) hazards.

## Sprint 5 — In-App Notifications
- [ ] **Kylle:** Build `NotificationService` (radius match on `Reported -> Verified` for `Critical`) and `AlertsController`.
- [ ] **Rc Fritz:** Wire `AlertSubscription` and `AlertNotification` persistence, unique `(HazardId, UserId)`, and unread count query.
- [ ] **Lorenz:** Add navbar unread badge and notification inbox cards.
- [ ] **Louis:** Build `Alerts/Index` (pin picker, `100 m–1000 m` radius slider, pin list, inbox + mark-as-read).

## Sprint 6 — Admin Dashboard, QA & Demo Polish
- [ ] **Rc Fritz:** Build `AdminController` KPIs, Approve/Reject/Forward/Repaired actions, and Notification Log query.
- [ ] **Kylle:** Audit transition guards, `[Authorize(Roles="Admin")]`, ownership checks, and integration tests.
- [ ] **Lorenz:** Polish `Admin/Dashboard`, `Admin/Notifications`, mobile views, and error/empty states.
- [ ] **Louis:** Run full QA test matrix, verify fixes, and finalize demo script.

## Definition of Done

- `dotnet build` passes with zero EF Core migration conflicts.
- Desktop and mobile viewports verified.
- No reporter email exposed in public HTML or JSON.
- Status transitions logged in `StatusHistory`.
