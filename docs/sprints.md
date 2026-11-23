# KalsadaAlert — Sprint Plan & Team Workflow

## 1. Team Ownership

| Member | Role | Owns |
| :--- | :--- | :--- |
| **John Kylle O. Colcol** | Backend Lead | MVC & Identity setup, Controllers, Core Services (`HazardService`, `AlertService`, `GeoHelper`, `FileUploadService`), PR merges |
| **Rc Fritz T. Clemente** | Backend & Database | EF Core Models, `ApplicationDbContext`, Migrations, Constraints, `DbSeeder`, `StatusHistory` & `AdminController` queries |
| **John Lorenz D. Abarejo** | Frontend & UI/UX | `_Layout.cshtml`, Bootstrap 5 responsive UI, Leaflet.js map styling, Severity/Status/Countdown badges, Razor Views |
| **Louis Martin F. Aguilon** | Frontend & QA/Testing | Report form pin picker & ~20 m duplicate warning UI, Search/Filter/Pagination UI, `MyAlerts` & `MyReports` views, QA test matrix |

---

## 2. Sprint Breakdown

### Sprint 1 — Foundation, Auth & Database (Week 1)
**Goal:** App runs locally with Identity login, seeded roles/data, and base responsive layout.

- [ ] **(Kylle)** Scaffold ASP.NET Core MVC project + ASP.NET Core Identity + `GeoHelper` & `FileUploadService`.
- [ ] **(Rc Fritz)** Implement `ApplicationUser`, 5 Entity models, `Enums.cs`, `ApplicationDbContext` constraints, initial migration, and `DbSeeder`.
- [ ] **(Lorenz)** Design `_Layout.cshtml` (role-aware navbar), Bootstrap 5 theme, and base Home/Map page shell with Leaflet.js centered on PUP-Manila.
- [ ] **(Louis)** Build Register/Login customization (privacy consent checkbox, optional display name/phone) and set up the QA test checklist.

### Sprint 2 — Reporting, Map, Confirmations & Alerts (Week 2)
**Goal:** Citizens can report hazards, see ~20 m duplicate warnings, confirm hazards to auto-verify, and receive nearby Critical alerts.

- [ ] **(Kylle)** Build `HazardsController` (`Create`, `Details`, `Confirm`, `MyReports`, `Edit/Withdraw`), `HazardService` (~20 m check + auto-verify at 3), and `AlertService` (In-App + optional Email + Simulated SMS Log).
- [ ] **(Rc Fritz)** Wire `StatusHistory` logging on every transition, `AlertSubscription` & `AlertLog` persistence, and Home JSON map-pin queries (privacy-safe DTOs).
- [ ] **(Lorenz)** Build public Leaflet map (`Home/Index`), custom severity markers/badges, `Hazards/Details` with repair countdown & timeline.
- [ ] **(Louis)** Build `Hazards/Create` (pin picker + photo preview + duplicate warning UI), `Home/List` (search, filters, pagination), `Hazards/MyReports`, and `Alerts/Index` (3 pins + inbox).

### Sprint 3 — Admin Dashboard, QA & Demo Polish (Week 3)
**Goal:** Staff/Admin workflow works end-to-end; all High-priority requirements pass testing.

- [ ] **(Rc Fritz)** Build `AdminController` dashboard KPIs (Reported, Verified, Forwarded, Overdue, Repaired), Approve/Reject/Forward/Repaired actions, and Alert Log query.
- [ ] **(Kylle)** Enforce transition guards, authorization/ownership audit, optional SMTP config, and final integration testing.
- [ ] **(Lorenz)** Polish `Admin/Dashboard` and `Admin/AlertLogs` views, mobile responsiveness check, and empty/error states.
- [ ] **(Louis)** Execute all Section 14 test cases (auth, privacy, uploads, ~20 m check, auto-verify, alerts, countdown), log bugs, and prepare demo script + slides.

---

## 3. Git Branching Workflow
1. **Never push directly to `main`** once coding starts.
2. Create a short branch per task:
   - `feat/db-models`
   - `feat/leaflet-map`
   - `feat/hazard-reporting`
   - `feat/admin-dashboard`
3. Open a Pull Request into `main` → quick review by **Kylle** (or another teammate) → merge.
4. Pull latest `main` before starting each new task (`git pull origin main`).

## 4. Definition of Done
- Builds cleanly with `dotnet build` and zero EF Core migration conflicts.
- Works on both desktop and mobile viewport sizes.
- No reporter email/phone exposed on public pages.
- Status changes appear in `StatusHistory`.
