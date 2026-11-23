# FUNCTIONAL SPECIFICATION DOCUMENT
## KalsadaAlert: Road Hazard Mapping and Alert System

| Field | Details |
| :--- | :--- |
| **Prepared by:** | John Kylle O. Colcol, Rc Fritz T. Clemente, John Lorenz D. Abarejo, Louis Martin F. Aguilon |
| **Course / Grade & Section:** | Bachelor of Science in Computer Science, [year and section] |
| **Subject:** | Application Development and Emerging Technologies |
| **Instructor:** | [Instructor's name] |
| **School:** | Polytechnic University of the Philippines (PUP) – Manila |
| **Version / date:** | Version 2.0 (Scoped for ASP.NET Core MVC) – November 23, 2026 |

---

## 1. Document Overview

This Functional Specification Document (FSD) describes what the **KalsadaAlert** road hazard mapping and alert system shall do: who uses it, which functions it provides, the rules it enforces, the data it keeps, the screens it shows, and the quality it must meet. This version scopes the project to a feasible, well-structured **ASP.NET Core Web App (Model-View-Controller)** academic MVP that serves as the basis for building, testing, and demonstrating the prototype. It states what the system does; Section 13 summarizes how it is built.

**Intended readers:** the course instructor and project adviser (for review and approval), the project team members (as the development reference), barangay and engineering office representatives (to confirm the dashboard workflow), and testers (as the source of test cases).

**Conventions:**
- Requirements are written with “shall” and carry an ID (for example, `FR-C3`) so that each can be traced to a test case.
- **Priority:** `High` means the feature must work in the MVP demonstration; `Medium` means Phase 2, built only if time allows; `Low` means a future possibility that will not be built in this version.
- Text in `[square brackets]` is a placeholder or an assumption that has not been verified yet. Replace it with confirmed information before final submission.

---

## 2. System Overview

Physical road hazards such as open manholes, deep potholes, collapsed pavement, and broken sidewalks often stay unresolved for months. Complaints are usually posted on social media, group chats, or passed by word of mouth. These posts rarely include exact GPS coordinates, are quickly buried, cannot be filtered or tracked, and do not warn the people who are about to pass the hazard.

The system is a mobile-friendly **ASP.NET Core MVC** web application where residents report road hazards with a photo and map pin, other users confirm them (“I see this too”), and nearby duplicate submissions (~20 m) trigger a warning linking users to confirm the existing hazard instead of creating clutter. Verified hazards appear on a public interactive map with a repair countdown. When a verified hazard is rated **Critical**, registered users whose saved alert area covers it receive **in-app and email alerts**, along with a **simulated SMS alert log** that demonstrates SMS dispatch readiness without carrier costs. Barangay or engineering staff (acting as Staff/Admin) use a unified dashboard to verify, forward, and close hazards, with every status change recorded in a traceable history.

**The problems the system addresses:**
- **Hazards stay unresolved for months.** Open manholes, deep potholes, and broken sidewalks remain in place with no clear repair timeline.
- **No exact location.** Social media complaints often lack GPS data, so repair crews cannot find the defect.
- **No warning for commuters.** People find out about a hazard only when they reach it.
- **Duplicate and scattered reports.** Many people report the same defect in different places, making it hard to count and prioritize.
- **No public accountability.** Residents cannot see whether a reported hazard was verified, forwarded, or repaired.

### Objectives

**General objective:** To develop and pilot a crowdsourced road hazard mapping and alert web application using ASP.NET Core MVC that helps residents report hazards, warns commuters of nearby critical defects, and tracks repairs in `[pilot area, e.g., PUP-Manila / Sta. Mesa]`.

**Specific objectives:**
1. To let registered users report a road hazard with a photo, hazard type, severity, and map pin.
2. To display verified hazards on a public Leaflet map with coordinates, photos, severity levels, and repair countdowns.
3. To prevent duplicate tickets by warning users of existing open hazards within ~20 m and letting them confirm existing hazards instead.
4. To send in-app and email alerts (plus a simulated SMS log) to registered users within `[500 m–1 km]` of a verified Critical hazard.
5. To provide a unified Staff/Admin dashboard that tracks each hazard from `Reported` to `Repaired` with an append-only status history.
6. To protect user privacy and data integrity through ASP.NET Core Identity, role-based authorization, hidden reporter details on public pages, upload validation, and audit logs.

---

## 3. Scope and Limitations

**Scope:** A working ASP.NET Core MVC prototype of the High-priority requirements in Section 5, demonstrated in `[one barangay or the area around PUP-Manila]` with seed data, test accounts, and volunteer testers. The roles are **Visitor**, **Citizen**, and **Staff/Admin** (combining moderation and barangay/engineering staff duties). The hazards covered are **Open Manhole**, **Deep Pothole**, **Collapsed Pavement**, and **Broken Sidewalk**. Deliverables are the ASP.NET Core MVC web application, the Staff/Admin dashboard, the in-app/email/simulated-SMS alert system, this FSD, and a test and evaluation report.

**Limitations:**
- The system records and shares hazard reports; it cannot force repairs or guarantee that government offices act.
- The system does not integrate with official city or DPWH systems in the MVP; staff update tickets through the KalsadaAlert dashboard.
- Severity is chosen by reporters and confirmed by citizens or staff, not by AI. `Verified` means community-confirmed or staff-approved, not an engineering inspection.
- **Zero-cost academic MVP:** Real carrier SMS gateways, SMS OTP login, Web Push/PWA offline mode, and two-way `STOP` SMS webhooks are out of scope for Phase 1. Alerts are delivered via in-app notifications and/or email, while SMS dispatch is simulated and recorded in the `AlertLog` so a real gateway can be plugged in later.
- Location accuracy depends on the user's device or manual pin placement on the map.
- Target repair days per severity are fixed default values in the MVP (e.g., Critical = 3 days, High = 7 days, Medium = 14 days, Low = 30 days) rather than a separate Settings CRUD module.
- AI severity suggestion, full multi-report ticket merging, route-based alerts, heat maps, native mobile apps, and citywide rollout are not part of the MVP.
- Only necessary user data (email, optional display name, optional phone number, saved alert pins, and report details) is collected, aligned with the principles of the Data Privacy Act of 2012 (RA 10173).

---

## 4. Users and Roles

| Role | Description | How the account is obtained |
| :--- | :--- | :--- |
| **Visitor** | Anyone not logged in. Can view the public map, hazard list, and details of verified/repaired hazards (read-only). Cannot report, confirm, or set alerts. | No account |
| **Citizen** | A registered resident, commuter, or student. Can report hazards, confirm existing hazards (“I see this too”), manage own reports, and register up to 3 alert areas. | Self-registration via ASP.NET Core Identity (Email + Password) |
| **Staff / Admin** | Combines moderation and barangay/engineering duties. Reviews unverified reports, approves or rejects them, forwards verified hazards to a responsible office, marks hazards `Repaired`, and views status histories and alert logs. | Created via database seed data (test accounts operated by group members during the demo) |

### Permission Matrix

| Action | Visitor | Citizen | Staff / Admin |
| :--- | :---: | :---: | :---: |
| Register and log in | Yes | Yes | Yes |
| View public map and verified/repaired hazard details | Yes | Yes | Yes |
| View unverified (`Reported`) hazards on the map/list | No | Yes | Yes |
| Create a hazard report | No | Yes | Yes |
| Edit or delete/withdraw own report while `Reported` | No | Own only | All (via Reject) |
| Confirm a hazard (“I see this too”) | No | Yes (not own) | No (approves directly) |
| Register and manage own alert locations (up to 3) | No | Yes | Yes |
| View own in-app alerts | No | Yes | Yes |
| Approve (`Verified`) or reject (`Rejected`) a report | No | No | Yes |
| Forward a verified hazard to a responsible office | No | No | Yes |
| Mark a hazard `Repaired` | No | No | Yes |
| View status history | Verified/Public timeline | All on details + own reports | All |
| View system-wide alert delivery log | No | No | Yes |
| View a reporter's email or phone number publicly | No | No | No (hidden on public views) |

---

## 5. Functional Requirements

Each requirement is numbered by module: **A** (accounts), **R** (reporting), **M** (duplicate prevention), **C** (confirmation and verification), **S** (map and search), **L** (alerts), **D** (dashboard and moderation), and **H** (history).

### 5.1 Accounts and Access (FR-A)

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| **FR-A1** | The system shall allow user registration, login, and logout using ASP.NET Core Identity (email and password), with an optional display name and optional Philippine mobile number. | High |
| **FR-A2** | Registration shall display a short data privacy notice and require the user's consent checkbox before creating an account. | High |
| **FR-A3** | New self-registered accounts shall automatically be assigned the `Citizen` role. `Staff/Admin` accounts shall be seeded in the database. | High |
| **FR-A4** | Visitors who are not logged in shall view only `Verified`, `Forwarded`, and `Repaired` hazards and shall not be able to report, confirm, or register alerts. | High |
| **FR-A5** | A logged-in user shall be able to enable or disable their alert subscriptions at any time from the My Alerts page. | High |
| **FR-A6** | The system shall optionally limit each user to `[5]` new reports per day to deter spam. | Medium |

### 5.2 Reporting (FR-R)

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| **FR-R1** | A logged-in user shall be able to create a hazard report with a photo, hazard type (`Open Manhole`, `Deep Pothole`, `Collapsed Pavement`, `Broken Sidewalk`), severity (`Low`, `Medium`, `High`, `Critical`), map coordinates (latitude/longitude), and an optional landmark/description. | High |
| **FR-R2** | The report form shall support browser geolocation (if permitted) and allow the user to click or drag a pin on a Leaflet map centered on the pilot area before submitting. | High |
| **FR-R3** | The system shall validate required fields and lengths on both client and server and reject submissions missing a photo or coordinates. | High |
| **FR-R4** | The system shall accept photos in `.jpg`, `.jpeg`, `.png`, or `.webp` format up to `5 MB`, store them under a randomly generated GUID filename in `wwwroot/uploads`, and reject invalid extensions or oversized files. | High |
| **FR-R5** | A new report shall be created with the status `Reported` and shall not appear to Visitors until its status becomes `Verified`. | High |
| **FR-R6** | A reporter shall be able to edit or withdraw their own report while its status is still `Reported`. | High |
| **FR-R7** | Public screens shall never display the reporter's name, email, or phone number, showing only “Reported by a resident.” | High |
| **FR-R8** | The report form shall display a short safety and privacy reminder (avoid photographing faces/license plates; stay out of traffic). | High |
| **FR-R9** | A logged-in user shall be able to view their own submissions under **My Reports** with current status and staff notes/rejection reasons. | High |

### 5.3 Duplicate Prevention (FR-M)

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| **FR-M1** | Before saving a new hazard report, the system shall check for any open hazard (`Reported`, `Verified`, or `Forwarded`) of the same hazard type within approximately `20 m` using a server-side Haversine distance calculation. | High |
| **FR-M2** | If a nearby open hazard exists, the system shall display a warning showing the existing hazard's photo, landmark, and a direct link to open it and tap “I see this too” instead of creating a duplicate. | High |
| **FR-M3** | If the user confirms it is a different hazard, they may proceed with submitting the new report, which Staff/Admin can still reject later if it is a duplicate. | High |

### 5.4 Confirmation and Verification (FR-C)

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| **FR-C1** | A logged-in Citizen shall be able to click **“I see this too”** on a `Reported` or `Verified` hazard to confirm it. | High |
| **FR-C2** | A user shall not be able to confirm their own report or confirm the same hazard more than once. | High |
| **FR-C3** | The system shall automatically change a `Reported` hazard's status to `Verified` when it reaches `3` total confirmations (counting the original reporter plus 2 other citizens). | High |
| **FR-C4** | Staff/Admin shall be able to manually approve (`Verified`) a `Reported` hazard without waiting for confirmations, or reject (`Rejected`) it with a required reason. | High |
| **FR-C5** | The system shall display the total confirmation count on every hazard card and details page. | High |

### 5.5 Map and Search (FR-S)

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| **FR-S1** | The system shall display an interactive Leaflet.js public map of `Verified` and `Forwarded` hazards showing pin, photo thumbnail, hazard type, severity, status, confirmation count, and days open. | High |
| **FR-S2** | Severity shall be indicated by both color and a text badge/label (Low, Medium, High, Critical) so it is readable without relying on color alone. | High |
| **FR-S3** | Users shall be able to filter hazards by hazard type, severity, and status (including a `Repaired` filter to view resolved hazards). | High |
| **FR-S4** | Users shall be able to search the hazard list by landmark/description text and sort by severity, newest, or confirmation count. | High |
| **FR-S5** | The hazard list view shall support pagination (e.g., 10–15 hazards per page). | High |
| **FR-S6** | `Rejected` hazards shall not appear on the public map or public list. | High |
| **FR-S7** | Logged-in Citizens shall be able to toggle/view `Reported` (Unverified) hazards clearly labeled as Unverified so they can confirm them. | High |
| **FR-S8** | Each hazard shall have a **Hazard Details** page displaying its photo, map pin, public metadata, repair countdown, and status history timeline. | High |

### 5.6 Alerts (FR-L)

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| **FR-L1** | A logged-in user shall be able to save up to `3` alert locations (e.g., Home, School, Commute) by placing a pin on the map and choosing a radius between `100 m` and `1000 m`. | High |
| **FR-L2** | When a hazard becomes `Verified` with severity `Critical`, the system shall find all active `AlertSubscription` records whose pin is within the user's chosen radius (via C# Haversine check) and dispatch alerts. | High |
| **FR-L3** | For each matched user, the system shall create an **in-app alert** (visible in their Alerts inbox/banner), optionally send an **email notification** (via SMTP if configured), and write a **Simulated SMS** entry to the `AlertLog`. | High |
| **FR-L4** | A user shall receive at most one alert per hazard per channel (preventing duplicate alerts). | High |
| **FR-L5** | The alert message shall include the hazard type, landmark/location note, severity, and a link to the Hazard Details page. | High |
| **FR-L6** | Every dispatched alert (hazard, recipient, channel, message, timestamp, status) shall be recorded in the `AlertLog` table and viewable by Staff/Admin. | High |
| **FR-L7** | Users shall be able to mark their in-app alerts as read. | Medium |

### 5.7 Dashboard and Moderation (FR-D)

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| **FR-D1** | The Staff/Admin dashboard shall list hazards prioritized by severity and confirmation count, with filters by status and type. | High |
| **FR-D2** | The dashboard shall display summary cards: `Reported` (awaiting review), `Verified` (awaiting forwarding), `Forwarded`, `Overdue` (past target date), and `Repaired`. | High |
| **FR-D3** | Staff/Admin shall be able to forward a `Verified` hazard to a responsible office selected from a predefined dropdown (e.g., Barangay Hall, City Engineering Office, DPWH) with an optional note. Status becomes `Forwarded`. | High |
| **FR-D4** | Staff/Admin shall be able to mark a `Verified` or `Forwarded` hazard as `Repaired` with a repair date and note, stopping the public repair countdown. | High |
| **FR-D5** | The system shall display a public **repair countdown** on `Verified` and `Forwarded` hazards starting from `VerifiedAt`, using fixed target response days per severity (`Critical: 3 days`, `High: 7 days`, `Medium: 14 days`, `Low: 30 days`). Hazards past `DueAt` shall display an **Overdue** badge. | High |
| **FR-D6** | Staff/Admin shall be able to reject a `Reported` or inappropriate hazard with a required reason (`Rejected`). | High |
| **FR-D7** | Staff/Admin shall be able to view the full `StatusHistory` and `AlertLog` for any hazard. | High |

### 5.8 History (FR-H)

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| **FR-H1** | Every hazard status change shall automatically insert a record into `StatusHistory` with `FromStatus`, `ToStatus`, `ChangedById` (null if triggered automatically by the system), `ChangedAt` (UTC), and `Note`. | High |
| **FR-H2** | `StatusHistory` and `AlertLog` shall be append-only; no UI screen shall allow editing or deleting history or alert log entries. | High |

---

## 6. Business Rules

| ID | Rule | Enforced by |
| :--- | :--- | :--- |
| **BR-01** | Reporter identities, emails, and phone numbers shall never appear on public views or public JSON endpoints. | Dedicated ViewModels / DTOs |
| **BR-02** | `Reported` (unverified) hazards are hidden from Visitors. Alerts trigger only for `Verified` `Critical` hazards. | Controller/Service LINQ query filters & AlertService |
| **BR-03** | A user can confirm a hazard only once and cannot confirm their own hazard. | EF Core unique index `(HazardId, UserId)` + Service check |
| **BR-04** | Submitting a hazard within ~20 m of an open hazard of the same type triggers a nearby-duplicate warning before saving. | `HazardService` (Haversine helper) |
| **BR-05** | A `Reported` hazard becomes `Verified` automatically upon reaching 3 confirmations (reporter + 2 citizens) or when approved by Staff/Admin. | `HazardService` |
| **BR-06** | A user receives at most one alert per hazard per channel. | EF Core unique index `(HazardId, UserId, Channel)` |
| **BR-07** | Status transitions follow only the allowed paths in Section 9. | Centralized status transition method in `HazardService` |
| **BR-08** | A status change, its `StatusHistory` entry, and countdown dates (`VerifiedAt`/`DueAt`/`RepairedAt`) are saved together in one database commit (`SaveChangesAsync`). | EF Core Unit of Work / transaction |
| **BR-09** | Only `Staff/Admin` can approve, reject, forward, or mark hazards `Repaired`. | `[Authorize(Roles = "Admin")]` |
| **BR-10** | Citizens can edit/withdraw only their own `Reported` hazards and manage only their own `AlertSubscription` rows. | Ownership check (`UserId == currentUserId`) |
| **BR-11** | Rejecting a hazard requires a written reason. | Model validation (`[Required]`) + Service check |
| **BR-12** | A report must include a valid photo (`.jpg`, `.jpeg`, `.png`, `.webp`, ≤ 5 MB) and valid coordinates. | Model validation + upload helper |
| **BR-13** | Each user may have at most 3 active `AlertSubscription` pins, each with a radius between 100 m and 1000 m. | Service & model validation |
| **BR-14** | All timestamps are stored in UTC and formatted to Philippine Standard Time (UTC+8) in views. | Application helper / Razor formatting |

---

## 7. Process Flows

The system uses a **verify-then-alert** model: a report stays unverified until 2 other citizens confirm it (3 total) or Staff/Admin approves it. Only verified hazards appear to the public, and only verified **Critical** hazards trigger alerts.

| Severity | Target Days | Handling Rule | Alert Behavior |
| :--- | :---: | :--- | :--- |
| **Critical** | 3 days | Highest priority on Staff Dashboard; shortest countdown. | In-app + Email + Simulated SMS Log to users in range |
| **High** | 7 days | Shown on public map & list; short countdown. | Map and list only |
| **Medium** | 14 days | Shown on public map & list; standard countdown. | Map and list only |
| **Low** | 30 days | Shown on public map & list; longer countdown. | Map and list only |

- **Citizen (Reporter):** Log in → open Report Hazard → upload photo, set pin on Leaflet map, choose type and severity → submit (if a same-type hazard exists within ~20 m, see warning & link to confirm it instead) → track under **My Reports**.
- **Citizen (Alert Subscriber):** Log in → open **My Alerts** → drop up to 3 pins with radius (100 m–1000 m) → receive in-app/email alert (and logged simulated SMS) whenever a nearby Critical hazard becomes Verified.
- **Staff / Admin:** Open **Admin Dashboard** → review `Reported` hazards → Approve (`Verified`) or Reject (`Rejected` with reason) → Forward `Verified` hazards to a responsible office (`Forwarded`) → Mark `Repaired` when fixed (stops countdown and logs history).

```mermaid
flowchart TD
    A["1. Citizen submits hazard (photo, pin, type, severity)"] --> B{"2. Same type open within ~20 m?"}
    B -- Yes --> C["Show warning + link to confirm existing hazard"]
    B -- No --> D["3. Save Hazard as Reported (not public)"]
    D --> E{"4. 3 confirmations OR Staff/Admin approval?"}
    E -- Rejected --> F["Status: Rejected (reason saved in history)"]
    E -- Approved / Verified --> G["5. Status: Verified (on public map, countdown starts)"]
    G --> H{"6. Severity == Critical?"}
    H -- Yes --> I["Dispatch In-App / Email + Simulated SMS Log to users in range"]
    H -- No --> J["7. Staff/Admin forwards to Responsible Office (Forwarded)"]
    I --> J
    J --> K["8. Staff/Admin marks Repaired (countdown stops, history saved)"]
```

---

## 8. Data Specification

The database consists of **5 custom tables** plus the standard **ASP.NET Core Identity** tables (`AspNetUsers`, `AspNetRoles`, etc.). `ApplicationUser` extends `IdentityUser` with `DisplayName` (optional) and `ConsentAt` (UTC).

### 8.1 Entities and Key Fields

| Entity | Purpose | Key Fields |
| :--- | :--- | :--- |
| **ApplicationUser** *(Identity)* | Registered user | `Id` (PK), `Email`, `PhoneNumber` (optional), `DisplayName` (optional), `ConsentAt`, `CreatedAt` |
| **Hazard** | One reported physical road hazard | `Id` (PK), `HazardType` (enum), `Severity` (enum), `Latitude` (double), `Longitude` (double), `LocationNote` (max 200), `Description` (max 500), `PhotoPath`, `Status` (enum), `ReporterId` (FK), `ConfirmationCount` (int), `ResponsibleOffice` (nullable string), `VerifiedAt`, `DueAt`, `RepairedAt`, `StaffNote`, `CreatedAt`, `UpdatedAt` |
| **Confirmation** | “I see this too” record | `Id` (PK), `HazardId` (FK), `UserId` (FK), `CreatedAt` |
| **AlertSubscription** | User's saved alert pin & radius | `Id` (PK), `UserId` (FK), `Label` (max 50), `Latitude` (double), `Longitude` (double), `RadiusMeters` (100–1000), `IsActive` (bool), `CreatedAt` |
| **AlertLog** | Append-only record of alerts sent | `Id` (PK), `HazardId` (FK), `UserId` (FK), `Channel` (`InApp` / `Email` / `SimulatedSMS`), `Message`, `IsRead` (bool), `DeliveryStatus`, `SentAt` |
| **StatusHistory** | Append-only status timeline | `Id` (PK), `HazardId` (FK), `FromStatus`, `ToStatus`, `ChangedById` (FK, nullable for System), `Note` (max 300), `ChangedAt` |

### 8.2 Relationships

| From | To | Relationship |
| :--- | :--- | :--- |
| `ApplicationUser` | `Hazard` | One user reports many hazards |
| `ApplicationUser` | `Confirmation` | One user confirms many hazards (once each) |
| `ApplicationUser` | `AlertSubscription` | One user has up to 3 alert areas |
| `Hazard` | `Confirmation` | One hazard has many confirmations |
| `Hazard` | `StatusHistory` | One hazard has many status history entries |
| `Hazard` | `AlertLog` | One hazard can trigger many alert logs |

### 8.3 Database Constraints

| Table | Constraint | Purpose |
| :--- | :--- | :--- |
| `Confirmation` | Unique `(HazardId, UserId)` | Prevents confirming the same hazard twice |
| `AlertLog` | Unique `(HazardId, UserId, Channel)` | Prevents duplicate alerts per user per hazard per channel |
| `AlertSubscription` | `RadiusMeters` between `100` and `1000` | Controls alert range |
| `Hazard` | Indexes on `(Status, Severity, HazardType, CreatedAt)` | Fast map, dashboard, and filter queries |
| `Hazard`, `StatusHistory`, `AlertLog` | `DeleteBehavior.Restrict` on key FKs | Preserves audit trail and prevents accidental cascade deletes |

---

## 9. Status Lifecycles

### 9.1 Hazard Statuses (5 Statuses)

| Status | Meaning |
| :--- | :--- |
| **Reported** | Submitted by a Citizen; waiting for confirmations or Staff/Admin approval. Hidden from Visitors. |
| **Verified** | Confirmed by 3 users or approved by Staff/Admin. Visible on public map; repair countdown starts. |
| **Forwarded** | Assigned by Staff/Admin to a responsible office (Barangay Hall, City Engineering, DPWH). |
| **Repaired** | Marked fixed by Staff/Admin. Repair countdown stops. Final state. |
| **Rejected** | Marked invalid, duplicate, or inappropriate by Staff/Admin (or withdrawn). Hidden publicly. Final state. |

### 9.2 Allowed Status Transitions

| From | To | Who | Condition |
| :--- | :--- | :--- | :--- |
| *(new)* | `Reported` | Citizen | Form & photo pass validation |
| `Reported` | `Verified` | System | Reaches 3 confirmations (reporter + 2 citizens) |
| `Reported` | `Verified` | Staff / Admin | Approved on dashboard |
| `Reported` | `Rejected` | Staff / Admin | Written reason required |
| `Verified` | `Forwarded` | Staff / Admin | Responsible office selected |
| `Forwarded` | `Repaired` | Staff / Admin | Repair date & note recorded |
| `Verified` | `Repaired` | Staff / Admin | Already fixed; note recorded |
| `Verified` / `Forwarded` | `Rejected` | Staff / Admin | Hidden as false/inappropriate; reason required |

*Alerts trigger only on the transition to `Verified` when `Severity == Critical`.*

---

## 10. User Interface Specification

Built with **ASP.NET Core Razor Views**, **Bootstrap 5** (mobile-first responsive layout), and **Leaflet.js** (OpenStreetMap tiles). Navigation links dynamically adapt to the user's role.

| Screen / View | Controller | Users | Key Elements |
| :--- | :--- | :--- | :--- |
| **Home / Public Map** | `HomeController` | All | Interactive Leaflet map with severity badges/markers, filter bar (type, severity, status), toggle for Unverified (Citizens), quick Report CTA |
| **Hazard List** | `HomeController` | All | Search by landmark, filter dropdowns, sort, paginated cards |
| **Register / Login** | `Identity` | Visitor | Email, password, optional display name/phone, privacy consent checkbox |
| **Report Hazard** | `HazardsController` | Citizen | Photo upload, clickable/draggable Leaflet pin, type & severity selectors, landmark/description, safety reminder, ~20 m nearby duplicate warning |
| **Hazard Details** | `HazardsController` | All | Photo, mini-map, severity badge, repair countdown / Overdue badge, confirmation count, “I see this too” button, Status History timeline |
| **My Reports** | `HazardsController` | Citizen | List of own reports with status, staff notes, and Edit/Withdraw buttons while `Reported` |
| **My Alerts** | `AlertsController` | Citizen | Manage up to 3 alert pins (Leaflet map + radius slider) + In-App Alerts inbox |
| **Admin Dashboard** | `AdminController` | Staff / Admin | Summary KPI cards, prioritized ticket table, Moderation queue (Verify/Reject), Forward modal/form, Mark Repaired form, Alert Log viewer |

**General UI requirements:**
- Consistent status and severity labels across all views; severity never uses color alone (always paired with text badge).
- Confirmation prompts before destructive or status-changing actions (`Reject`, `Mark Repaired`).
- Clear inline validation messages using ASP.NET MVC `asp-validation-for` helpers.

---

## 11. Non-Functional Requirements

| Category | Requirement | Verification |
| :--- | :--- | :--- |
| **Security** | ASP.NET Core Identity password hashing & cookie auth; `[Authorize]` role checks; `[ValidateAntiForgeryToken]` on POST forms; parameterized EF Core queries; Razor automatic HTML encoding; secrets stored in User Secrets / environment variables (never committed to Git). | Security & authorization test cases; repo review |
| **Privacy** | Reporter email/phone hidden on all public views and JSON endpoints; privacy consent recorded on registration. | Public screen & DevTools inspection |
| **File Uploads** | Extension allowlist (`.jpg`, `.jpeg`, `.png`, `.webp`), 5 MB size cap, GUID filenames stored in `wwwroot/uploads`. | Invalid upload tests |
| **Integrity** | Unique DB constraints prevent duplicate confirmations and duplicate alerts; atomic `SaveChangesAsync` keeps status + history in sync. | Integrity test cases |
| **Auditability** | Every status transition and alert dispatch is saved in append-only `StatusHistory` and `AlertLog` tables. | Inspect DB & UI timelines |
| **Cost Control** | Zero paid third-party dependencies required for the demo (OpenStreetMap + Leaflet + In-App/Email + Simulated SMS Log). | Architecture review |
| **Usability & Responsiveness** | Mobile-friendly Bootstrap 5 layout usable on phone and desktop browsers (Chrome, Edge). | Manual cross-device testing |
| **Performance** | Map and list views load in under 3 seconds with ~200 seeded hazards. | Manual browser timing |
| **Maintainability** | Single ASP.NET Core MVC repository with clean separation (Models, ViewModels, Services, Controllers, Views) and Git branching/PR workflow. | GitHub repository review |

---

## 12. Validation, Error Handling, and Exceptional Scenarios

| Scenario | Required System Behavior |
| :--- | :--- |
| **Duplicate report nearby (~20 m)** | Shows a warning banner with the existing hazard's photo and a link to confirm it; user may confirm existing or override if genuinely different. |
| **Self-confirmation or double confirmation** | Blocked by both UI (button disabled/hidden) and server/DB unique constraint with a friendly message. |
| **Invalid or oversized photo (> 5 MB)** | Rejected with an inline validation error; nothing is saved to disk or DB. |
| **Missing coordinates / GPS denied** | User can manually click the Leaflet map to drop a pin; form cannot submit without coordinates. |
| **Unauthorized URL access** | Citizen opening `/Admin` or another user's Edit/Alert URL receives `403 Access Denied` / `404 Not Found`. |
| **Illegal status transition** | Blocked in `HazardService` (e.g., cannot move `Repaired` back to `Reported`); returns error message without modifying DB. |
| **Email SMTP not configured / fails** | Failure is caught and logged in `AlertLog`, while the In-App alert and Simulated SMS log entry still succeed cleanly. |
| **Hazard passes target repair date** | Public details page and Admin Dashboard automatically highlight the hazard as **Overdue**. |

---

## 13. System Architecture and Technology

KalsadaAlert is a monolithic **ASP.NET Core Web App (Model-View-Controller)** using **C# / .NET 8** (or `.NET 9`), **Entity Framework Core**, and **SQL Server (LocalDB) / SQLite**. Maps are rendered on Razor views using **Leaflet.js** with **OpenStreetMap** tiles.

| Layer | Responsibility | Not Allowed |
| :--- | :--- | :--- |
| **Views (Razor + Bootstrap 5 + Leaflet.js)** | Mobile-first UI, forms, map rendering, client-side validation hints. | Direct DB access or business rule enforcement |
| **Controllers (`Home`, `Hazards`, `Alerts`, `Admin`)** | HTTP routing, `[Authorize]` checks, ModelState validation, calling Services, returning Views/JSON. | Complex raw SQL or duplicated business logic |
| **Services (`HazardService`, `AlertService`, `GeoHelper`, `FileUploadService`)** | Verification rules, Haversine distance checks (~20 m & alert radius), status transitions, countdown calculation, alert dispatch (In-App/Email/Simulated SMS), upload validation. | Knowledge of HTTP/Razor UI details |
| **Data Layer (EF Core `ApplicationDbContext` + SQL Server/SQLite)** | Entities, Identity tables, unique indexes, foreign keys, migrations, and seed data. | UI formatting logic |

---

## 14. Testing and Acceptance Criteria

| Test Area | Example Test Cases | Pass Criteria |
| :--- | :--- | :--- |
| **Accounts & Auth** | Register with consent, login, logout; Visitor tries `/Hazards/Create`; Citizen tries `/Admin`. | Auth works; unauthorized routes blocked (`401`/`403`). |
| **Reporting & Uploads** | Submit valid report; submit without photo; upload `.exe` or >5 MB file; edit/withdraw own `Reported` hazard. | Validation errors shown; valid photo saved with GUID name; invalid files rejected. |
| **Duplicate Warning** | Submit same hazard type within 20 m; submit different type at same spot; submit >50 m away. | Warning appears only for same type within ~20 m. |
| **Confirmations & Verification** | Confirm own report; confirm twice; reach 3 confirmations; Staff approves/rejects manually. | Rules enforced; status auto-updates to `Verified` at 3; history logged. |
| **Map, Filters & Privacy** | Filter by type/severity/status; search landmark; inspect public page HTML/JSON as Visitor. | Accurate results; `Reported`/`Rejected` hidden from Visitors; no email/phone exposed. |
| **Alerts** | Verify a `Critical` hazard inside and outside a user's saved radius; verify a `Medium` hazard. | Only users in range of `Critical` get 1 alert per channel; `AlertLog` populated. |
| **Dashboard & Countdown** | Forward hazard, mark `Repaired`, test past-due hazard, attempt illegal transition. | Countdown starts at `Verified`, stops at `Repaired`, shows `Overdue`; illegal transition blocked. |

### Acceptance Criteria
1. **100% of High-priority requirements** in Section 5 work end-to-end in the live ASP.NET Core MVC demo.
2. **All 3 roles** (Visitor, Citizen, Staff/Admin) enforce permissions accurately.
3. **Zero personal data leaks** (reporter email/phone) on public screens.
4. **Complete audit trail** (`StatusHistory` and `AlertLog`) for all tested scenarios.
5. **Clean GitHub workflow** with contributions from all four group members.

---

## 15. Development Plan

The team builds vertically feature-by-feature using Git feature branches and Pull Requests into `main`:

| Phase | Activities | Deliverable |
| :--- | :--- | :--- |
| **1. Setup & Database** | GitHub repo setup, ASP.NET Core MVC + Identity scaffold, EF Core models, migrations, and seed data | Running empty MVC app with DB & seeded roles |
| **2. Core Reporting & Map** | Public Leaflet map, Hazard List with filters, Report form + photo upload + ~20 m Haversine check | Working public map and hazard submission |
| **3. Verification & Alerts** | “I see this too” confirmations, auto-verification, My Alerts pins, In-App/Email + Simulated SMS dispatcher | End-to-end verify-then-alert flow |
| **4. Staff Dashboard & History** | Admin Dashboard KPIs, Verify/Reject/Forward/Repaired actions, Repair Countdown, Status History & Alert Log views | Complete Admin workflow |
| **5. Testing & Demo Prep** | Execute Section 14 test cases, UI polish, bug fixes, seed demo data, final documentation & presentation | Tested MVP prototype & presentation |

---

## 16. Timeline & Team Assignments

### Team Roles

| Member | Primary Track | Assigned Responsibilities |
| :--- | :--- | :--- |
| **John Kylle O. Colcol** | **Backend (Lead)** | ASP.NET Core MVC & Identity setup, Controllers, Core Services (`HazardService`, `AlertService`, Haversine distance helper, file upload validation), GitHub repo & PR integration |
| **Rc Fritz T. Clemente** | **Backend & Database** | EF Core Models, `ApplicationDbContext`, Migrations, Constraints & Seed Data, `StatusHistory` & `AlertLog` persistence, Admin Dashboard LINQ queries |
| **John Lorenz D. Abarejo** | **Frontend & UI/UX** | UI/UX wireframes, Bootstrap 5 responsive layouts, Razor Views (`Home`, `Hazards`, `Admin`), Leaflet.js map styling, severity/countdown badges |
| **Louis Martin F. Aguilon** | **Frontend & QA/Testing** | Interactive forms (pin picker, duplicate warning UI, filters/pagination), client-side validation, My Alerts / My Reports views, QA test execution & documentation |

### Schedule *(Tentative)*

| Task | Target Window | Lead(s) |
| :--- | :--- | :--- |
| Finalize FSD v2 & Repo Setup | Week 1 (Nov 23–25) | John Kylle O. Colcol, All Members |
| DB Schema, Migrations, Identity & Base Layout | Week 1 (Nov 25–28) | Rc Fritz T. Clemente, John Kylle O. Colcol, John Lorenz D. Abarejo |
| Public Map, Reporting, Uploads & ~20 m Check | Week 2 (Nov 29–Dec 2) | John Kylle O. Colcol, John Lorenz D. Abarejo, Louis Martin F. Aguilon |
| Confirmations, Alerts & Staff Dashboard | Week 2–3 (Dec 3–Dec 7) | Rc Fritz T. Clemente, John Kylle O. Colcol, Louis Martin F. Aguilon |
| Internal Testing, Bug Fixes & Demo Prep | Week 3 (Dec 8–Dec 11) | Louis Martin F. Aguilon, All Members |
| Final Documentation & Demonstration | `[Final Demo Date]` | All Members |

*Adviser: `[Instructor / Adviser Name]` – guidance and review.*

---

## 17. Assumptions, Dependencies, and Open Issues

| ID | Item | Status |
| :--- | :--- | :--- |
| **OI-1** | Pilot demonstration area is `[PUP-Manila / Sta. Mesa area]`. | Working baseline; confirm with group |
| **OI-2** | Staff/Admin workflows are demonstrated using seeded test accounts (no live barangay integration required in MVP). | Confirmed |
| **OI-3** | Thresholds: `3` confirmations to auto-verify, `20 m` nearby duplicate warning, `100 m–1000 m` alert radius, max `3` alert pins per user. | Working defaults |
| **OI-4** | Fixed target repair days: Critical (`3`), High (`7`), Medium (`14`), Low (`30`). | Working defaults |
| **OI-5** | Optional SMTP credentials (e.g., Gmail App Password or Mailtrap) for real email alert testing alongside In-App + Simulated SMS log. | Optional; In-App + Simulated SMS works offline |
| **OI-6** | Database engine: SQL Server LocalDB (Visual Studio default) or SQLite for easy cross-machine sharing. | To be finalized by Backend team |

---

## Glossary

| Term | Meaning |
| :--- | :--- |
| **Hazard** | A physical road defect (Open Manhole, Deep Pothole, Collapsed Pavement, Broken Sidewalk). |
| **Confirmation (“I see this too”)** | A Citizen's tap verifying they also saw a reported hazard. Reaching 3 total confirmations auto-verifies the hazard. |
| **Verified** | A hazard confirmed by 3 users or approved by Staff/Admin. Visible publicly and starts the repair countdown. |
| **Severity** | Danger level (`Low`, `Medium`, `High`, `Critical`). Only `Critical` verified hazards trigger alerts. |
| **Haversine Formula** | Standard math formula used in C# to compute distance in meters between two latitude/longitude points without needing PostGIS. |
| **Alert Area** | A saved pin and radius (100 m–1000 m) belonging to a user. |
| **Simulated SMS Log** | An `AlertLog` entry recording the SMS payload that would be sent via a gateway, allowing zero-cost testing and demonstration. |
| **Repair Countdown** | Public timer from `VerifiedAt` to `DueAt` based on severity target days; stops when marked `Repaired`. |
| **Status History** | Append-only audit log of every status transition for a hazard. |
| **RA 10173** | Philippine Data Privacy Act of 2012. |
| **DPWH** | Department of Public Works and Highways. |
