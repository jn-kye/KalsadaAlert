# KalsadaAlert — Features & Product Requirements (PRD)

## 1. Product Goal
Help residents and commuters around **PUP-Manila / Sta. Mesa** report road hazards (open manholes, deep potholes, collapsed pavement, broken sidewalks) with exact map pins, crowd-verify reports to cut noise, warn nearby commuters of Critical hazards via **In-App Notifications**, and track repairs publicly through a 100% cost-free **ASP.NET Core MVC** web app.

---

## 2. Target Users
- **Visitor (Public):** Browses verified hazards on the map/list and checks repair countdowns.
- **Citizen (Registered):** Reports hazards, confirms others' reports (“I see this too”), tracks own reports, saves up to 3 alert areas, and receives in-app notifications.
- **Staff / Admin (Barangay / Engineering):** Verifies or rejects reports, forwards verified hazards to responsible offices, marks hazards repaired, and audits status/notification logs.

---

## 3. Core Features (MVP — High Priority)

### F1. Accounts & Role-Based Access
- Email + Password registration/login via **ASP.NET Core Identity** (optional Display Name).
- Mandatory **Data Privacy consent checkbox** during registration.
- Roles: `Citizen` (default on signup) and `Admin` (seeded).
- **Acceptance Criteria:** Visitors cannot access `/Hazards/Create`, `/Alerts`, or `/Admin`; Citizens receive `403` on `/Admin`.

### F2. Centralized Hazard Reporting & List
- Form captures: photo (`.jpg/.jpeg/.png/.webp`, ≤ 5 MB), hazard type, severity, clickable/draggable Leaflet map pin (plus optional browser GPS), and landmark/description.
- Displays a safety & privacy reminder (no faces/license plates; stay out of traffic).
- Paginated hazard list with search by landmark, filters (type, severity, status including `Repaired`), and sorting.
- Citizens can view, edit, or withdraw their own reports under **My Reports** while status is `Reported`.
- **Acceptance Criteria:** Invalid files or missing coordinates are rejected; valid photos are saved with GUID filenames in `wwwroot/uploads`; reporter email never appears publicly.

### F3. Interactive Map & Duplicate Prevention (~20 m Warning)
- Interactive **Leaflet.js** map (OpenStreetMap) displaying `Verified` and `Forwarded` hazards with **color + text severity badges**.
- Server checks open hazards of the same type within **~20 m** (C# Haversine) before saving and shows a warning with a link to confirm the existing hazard instead.
- Logged-in Citizens can toggle `Reported` (Unverified) hazards on the map/list to confirm them.
- **Acceptance Criteria:** Same-type report within ~20 m triggers warning; `Rejected` hazards never appear publicly.

### F4. Community Confirmation & Verification
- Citizens click **“I see this too”** on `Reported` or `Verified` hazards.
- Blocked from confirming own report or confirming twice (DB unique constraint).
- Reaching **3 total confirmations** (reporter + 2 citizens) automatically flips status to `Verified` and starts the repair countdown.
- **Acceptance Criteria:** Confirmation count updates immediately; auto-verification logs a `StatusHistory` entry with `ChangedById = null`.

### F5. In-App Critical Hazard Notifications (100% Cost-Free)
- Citizens save up to **3 alert areas** (label, map pin, radius `100 m–1000 m`, active toggle).
- When a `Critical` hazard becomes `Verified`, users whose active pin is within radius automatically receive an **In-App Notification** (shown in **My Alerts** inbox with an unread badge in the navbar).
- Citizens can mark notifications as read.
- **Acceptance Criteria:** At most 1 notification per user per hazard; non-Critical hazards do not trigger notifications; zero external paid services required.

### F6. Staff / Admin Dashboard & Repair Countdown
- Summary KPIs: `Reported`, `Verified`, `Forwarded`, `Overdue`, `Repaired`.
- Actions: **Approve** (`Verified`), **Reject** (`Rejected`, reason required), **Forward** to Responsible Office (`Barangay Hall`, `City Engineering Office`, `DPWH`), and **Mark Repaired** (date + note, stops countdown).
- Public **Repair Countdown** starts at `VerifiedAt` using fixed target days (`Critical: 3d`, `High: 7d`, `Medium: 14d`, `Low: 30d`); displays **Overdue** badge when past due.
- Append-only **Status History** timeline on Hazard Details and **Notification Log** viewer in Admin.
- **Acceptance Criteria:** Illegal status transitions are blocked; every transition atomically writes to `StatusHistory`.

---

## 4. Out of Scope (Phase 2 / Future)
- SMS alerts, SMS gateways (Semaphore/Twilio), SMS OTP login, and `STOP` webhooks (avoided to keep the project strictly cost-free).
- Email SMTP notifications, Web Push, and Progressive Web App (PWA) offline mode.
- Full multi-photo ticket merging (`HazardTicket` + `HazardReport`).
- PostGIS spatial database, EXIF stripping, AI severity scoring, and official DPWH/LGU API integration.
