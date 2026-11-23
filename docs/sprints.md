# KalsadaAlert — Sprint Plan & Team Workflow

We build incrementally in **6 small, focused sprints**—starting with the centralized reporting system, then layering on the map, community verification, in-app notifications, and finally the Staff/Admin dashboard.

## 1. Team Ownership

| Member | Role | Owns |
| :--- | :--- | :--- |
| **John Kylle O. Colcol** | Backend Lead | MVC & Identity setup, Controllers, Core Services (`HazardService`, `NotificationService`, `GeoHelper`, `FileUploadService`), PR merges |
| **Rc Fritz T. Clemente** | Backend & Database | EF Core Models, `ApplicationDbContext`, Migrations, Constraints, `DbSeeder`, `StatusHistory` & `AdminController` queries |
| **John Lorenz D. Abarejo** | Frontend & UI/UX | `_Layout.cshtml`, Bootstrap 5 responsive UI, Leaflet.js map styling, Severity/Status/Countdown badges, Razor Views |
| **Louis Martin F. Aguilon** | Frontend & QA/Testing | Interactive forms (pin picker, duplicate warning UI, filters/pagination), `MyAlerts` & `MyReports` views, QA test matrix |

---

## 2. Incremental Sprint Breakdown

### Sprint 1 — Project Setup, Auth & Database Foundation
**Goal:** Everyone can clone, run the app locally, register/log in, and see the base layout.
- [ ] **(Kylle)** Scaffold ASP.NET Core MVC project + ASP.NET Core Identity (`Citizen`, `Admin` roles).
- [ ] **(Rc Fritz)** Create `ApplicationUser`, 5 Entity models, `Enums.cs`, `ApplicationDbContext` constraints, initial migration, and `DbSeeder`.
- [ ] **(Lorenz)** Build `_Layout.cshtml` (role-aware navbar) and base Bootstrap 5 theme.
- [ ] **(Louis)** Customize Register/Login pages (add Data Privacy consent checkbox & optional Display Name) and prepare QA test checklist.

### Sprint 2 — Centralized Report System (CRUD, Uploads & List)
**Goal:** Citizens can submit road hazards with photos, browse/filter/search the centralized list, and manage their own reports.
- [ ] **(Kylle)** Build `FileUploadService` (JPG/PNG/WEBP, ≤ 5 MB, GUID filename in `wwwroot/uploads`) and `HazardsController` (`Create`, `Details`, `MyReports`, `Edit`, `Withdraw`).
- [ ] **(Rc Fritz)** Wire `Hazard` persistence, initial `StatusHistory` creation, and public-safe list/search/filter/pagination queries (hiding reporter email).
- [ ] **(Lorenz)** Build `Hazards/Details` and `Home/List` Razor views with severity text+color badges.
- [ ] **(Louis)** Build `Hazards/Create` (with safety/privacy reminder & photo preview), `Hazards/MyReports`, and list search/filter/pagination UI.

### Sprint 3 — Interactive Map & Duplicate Warning Integration
**Goal:** Verified hazards appear on a live Leaflet.js map, reporters drop pins on the map, and ~20 m duplicates trigger a warning.
- [ ] **(Kylle)** Implement `GeoHelper` (C# Haversine formula) and ~20 m same-type open-hazard duplicate check in `HazardService`.
- [ ] **(Rc Fritz)** Add public-safe JSON map-pin endpoint (`/Home/MapPins`) excluding reporter personal info.
- [ ] **(Lorenz)** Build `Home/Index` interactive Leaflet.js map centered on PUP-Manila with custom severity markers and popups.
- [ ] **(Louis)** Add clickable/draggable Leaflet pin picker (plus optional browser GPS) to `Hazards/Create` and build the ~20 m nearby-hazard warning banner linking to confirm the existing hazard.

### Sprint 4 — Community Verification, Status History & Repair Countdown
**Goal:** Citizens can confirm hazards (“I see this too”), hazards auto-verify at 3 confirmations, and verified hazards display a public repair countdown and timeline.
- [ ] **(Kylle)** Implement `HazardService.ConfirmAsync` (block self/double confirm, auto-verify at 3, set `VerifiedAt` & `DueAt`).
- [ ] **(Rc Fritz)** Wire append-only `StatusHistory` logging on every transition and enforce unique `(HazardId, UserId)` constraint.
- [ ] **(Lorenz)** Add the Repair Countdown / Overdue badge and Status History timeline UI to `Hazards/Details`.
- [ ] **(Louis)** Add the “I see this too” button + logged-in Citizen toggle for Unverified (`Reported`) hazards on the map/list.

### Sprint 5 — In-App Notifications Integration
**Goal:** Citizens save up to 3 alert areas and automatically receive In-App Notifications when a Critical hazard is verified nearby.
- [ ] **(Kylle)** Build `NotificationService` (Haversine radius matching on `Reported → Verified` for `Critical` hazards) and `AlertsController` (manage up to 3 pins + mark as read).
- [ ] **(Rc Fritz)** Wire `AlertSubscription` and `AlertNotification` persistence with unique `(HazardId, UserId)` constraint and unread count query.
- [ ] **(Lorenz)** Add navbar unread notification badge and design the In-App Notifications inbox cards.
- [ ] **(Louis)** Build `Alerts/Index` (Leaflet pin picker + radius slider `100 m–1000 m`, pin list, and In-App Alerts inbox).

### Sprint 6 — Staff / Admin Dashboard, QA & Demo Polish
**Goal:** Unified Staff/Admin workflow works end-to-end and all Must requirements pass QA testing.
- [ ] **(Rc Fritz)** Build `AdminController` KPI cards (`Reported`, `Verified`, `Forwarded`, `Overdue`, `Repaired`), Approve/Reject/Forward/Repaired actions, and Notification Log query.
- [ ] **(Kylle)** Audit transition guards, `[Authorize(Roles = "Admin")]` & ownership checks, and final integration testing.
- [ ] **(Lorenz)** Polish `Admin/Dashboard` and `Admin/Notifications` views, mobile responsiveness, and empty/error states.
- [ ] **(Louis)** Execute full QA test matrix (auth, privacy, uploads, ~20 m check, auto-verify, in-app alerts, countdown), log/verify fixes, and prep demo script.

---

## 3. Git Branching Workflow
1. **Never push directly to `main`** once coding starts.
2. Create a short branch per task (e.g., `feat/centralized-reports`, `feat/leaflet-map`, `feat/in-app-notifications`).
3. Open a Pull Request into `main` → quick review by a teammate → merge.
4. Pull latest `main` before starting each new sprint task (`git pull origin main`).

## 4. Definition of Done
- Builds cleanly with `dotnet build` and zero EF Core migration conflicts.
- Works on both desktop and mobile viewport sizes.
- No reporter email or personal info exposed on public pages or JSON.
- Every status change is recorded in `StatusHistory`.
