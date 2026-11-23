# KalsadaAlert — Features & Product Requirements (PRD)

## 1. Product Goal
Help residents and commuters around **PUP-Manila / Sta. Mesa** report road hazards (open manholes, deep potholes, collapsed pavement, broken sidewalks) with exact map pins, crowd-verify reports to cut noise, warn nearby commuters of Critical hazards, and track repairs publicly through an **ASP.NET Core MVC** web app.

---

## 2. Target Users
- **Visitor (Public):** Browses verified hazards on the map/list and checks repair countdowns.
- **Citizen (Registered):** Reports hazards, confirms others' reports (“I see this too”), tracks own reports, and saves up to 3 alert areas.
- **Staff / Admin (Barangay / Engineering):** Verifies or rejects reports, forwards verified hazards to responsible offices, marks hazards repaired, and audits alert/status logs.

---

## 3. Core Features (MVP — High Priority)

### F1. Accounts & Role-Based Access
- Email + Password registration/login via **ASP.NET Core Identity** (optional Display Name & Phone Number).
- Mandatory **Data Privacy consent checkbox** during registration.
- Roles: `Citizen` (default on signup) and `Admin` (seeded).
- **Acceptance Criteria:** Visitors cannot access `/Hazards/Create`, `/Alerts`, or `/Admin`; Citizens receive `403` on `/Admin`.

### F2. Public Danger Map & Hazard List
- Interactive **Leaflet.js** map (OpenStreetMap) displaying `Verified` and `Forwarded` hazards.
- Severity shown with **both color and text badge** (`Low`, `Medium`, `High`, `Critical`).
- Filter by hazard type, severity, and status (including `Repaired`); search by landmark; paginated list view.
- Logged-in Citizens can toggle `Reported` (Unverified) hazards to confirm them.
- **Acceptance Criteria:** Reporter email/phone never appears in public views or map JSON; `Rejected` hazards never appear publicly.

### F3. Hazard Reporting & Duplicate Prevention (~20 m Warning)
- Form captures: photo (`.jpg/.jpeg/.png/.webp`, ≤ 5 MB), hazard type, severity, clickable/draggable Leaflet map pin (plus optional browser GPS), and landmark/description.
- Displays a safety & privacy reminder (no faces/license plates; stay out of traffic).
- Server checks open hazards of the same type within **~20 m** (C# Haversine) and shows a warning with a link to confirm the existing hazard instead.
- Citizens can view, edit, or withdraw their own reports under **My Reports** while status is `Reported`.
- **Acceptance Criteria:** Invalid files or missing coordinates are rejected; valid photos are saved with GUID filenames in `wwwroot/uploads`.

### F4. Community Confirmation & Verification
- Citizens click **“I see this too”** on `Reported` or `Verified` hazards.
- Blocked from confirming own report or confirming twice (DB unique constraint).
- Reaching **3 total confirmations** (reporter + 2 citizens) automatically flips status to `Verified` and starts the repair countdown.
- **Acceptance Criteria:** Confirmation count updates immediately; auto-verification logs a `StatusHistory` entry with `ChangedById = null`.

### F5. Critical Hazard Alerts (Zero-Cost MVP)
- Citizens save up to **3 alert areas** (label, map pin, radius `100 m–1000 m`, active toggle).
- When a `Critical` hazard becomes `Verified`, users whose active pin is within radius receive:
  1. **In-App Alert** (shown on **My Alerts** inbox)
  2. **Simulated SMS Log** entry (recorded in `AlertLog` for Admin audit & demo)
  3. **Email Alert** *(optional via SMTP if configured)*
- **Acceptance Criteria:** At most 1 alert per user per hazard per channel; non-Critical hazards do not trigger alerts.

### F6. Staff / Admin Dashboard & Repair Countdown
- Summary KPIs: `Reported`, `Verified`, `Forwarded`, `Overdue`, `Repaired`.
- Actions: **Approve** (`Verified`), **Reject** (`Rejected`, reason required), **Forward** to Responsible Office (`Barangay Hall`, `City Engineering Office`, `DPWH`), and **Mark Repaired** (date + note, stops countdown).
- Public **Repair Countdown** starts at `VerifiedAt` using fixed target days (`Critical: 3d`, `High: 7d`, `Medium: 14d`, `Low: 30d`); displays **Overdue** badge when past due.
- Append-only **Status History** timeline on Hazard Details and **Alert Log** viewer in Admin.
- **Acceptance Criteria:** Illegal status transitions are blocked; every transition atomically writes to `StatusHistory`.

---

## 4. Out of Scope (Phase 2 / Future)
- Paid carrier SMS gateway, SMS OTP login, and two-way `STOP` webhooks.
- Progressive Web App (PWA) offline caching & Web Push notifications.
- Full multi-photo ticket merging (`HazardTicket` + `HazardReport`).
- PostGIS spatial database, EXIF stripping, AI severity scoring, and official DPWH/LGU API integration.
