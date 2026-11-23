# Features (PRD)

## Feature Map

```text
KalsadaAlert/
├── F1. Auth & Roles                 # ASP.NET Identity (Visitor, Citizen, Admin) + privacy consent
├── F2. Centralized Reporting        # Photo upload, 4 hazard types, 4 severities, My Reports, list
├── F3. Map & Duplicate Check        # Leaflet.js map, pin picker, ~20m Haversine nearby warning
├── F4. Community Verification       # "I see this too", auto-verify at 3, StatusHistory
├── F5. In-App Notifications         # Max 3 alert pins (100m-1000m), Critical alerts, unread badge
└── F6. Admin Dashboard & Countdown  # KPIs, Approve/Reject/Forward/Repaired, Overdue, logs
```

## Requirements & Acceptance Criteria

### F1. Accounts & Role-Based Access
- Email + Password registration/login via ASP.NET Core Identity with optional `DisplayName` and mandatory Data Privacy consent checkbox.
- Roles: `Citizen` (default on signup) and `Admin` (seeded).
- **Done when:** Visitors are redirected to Login on `/Hazards/Create`, `/Alerts`, `/Admin`; Citizens receive `403` on `/Admin`.

### F2. Centralized Hazard Reporting & List
- Report form fields: photo (`.jpg/.jpeg/.png/.webp`, `<= 5 MB`), `HazardType` (`OpenManhole`, `DeepPothole`, `CollapsedPavement`, `BrokenSidewalk`), `HazardSeverity` (`Low`, `Medium`, `High`, `Critical`), coordinates, optional landmark/description.
- Displays safety/privacy reminder on the form.
- Paginated hazard list with landmark search, filters (type, severity, status including `Repaired`), and sorting.
- **My Reports:** Citizens view, edit, or withdraw own `Reported` hazards.
- **Done when:** Invalid uploads/missing coordinates are rejected; valid photos save under GUID names in `wwwroot/uploads`; reporter email never appears publicly.

### F3. Interactive Map & Duplicate Prevention (~20 m)
- Leaflet.js map displaying `Verified` and `Forwarded` hazards with color + text severity badges.
- Server checks open same-type hazards within `~20 m` (C# Haversine) before saving and links users to confirm the existing hazard instead.
- Logged-in Citizens can toggle `Reported` (Unverified) hazards on the map/list.
- **Done when:** Same-type report within `20 m` shows warning banner; `Rejected` hazards never appear publicly.

### F4. Community Verification
- Citizens click "I see this too" on `Reported` or `Verified` hazards; self-confirm and duplicate confirm are blocked.
- Reaching `3` total confirmations (reporter + 2 citizens) automatically transitions status to `Verified` and starts the repair countdown.
- **Done when:** Auto-verification updates status, sets `VerifiedAt`/`DueAt`, and writes a `StatusHistory` entry (`ChangedById = null`).

### F5. In-App Critical Hazard Notifications
- Citizens save up to `3` alert areas (label, map pin, radius `100 m–1000 m`, active toggle).
- Verified `Critical` hazards create an `AlertNotification` for each active subscriber in range.
- Navbar displays unread count badge; **My Alerts** lists notifications with mark-as-read.
- **Done when:** At most 1 notification per `(HazardId, UserId)`; non-Critical hazards trigger none.

### F6. Staff / Admin Dashboard & Repair Countdown
- KPI cards: `Reported`, `Verified`, `Forwarded`, `Overdue`, `Repaired`.
- Actions: Approve (`Verified`), Reject (`Rejected`, reason required), Forward (`Barangay Hall`, `City Engineering Office`, `DPWH`), Mark Repaired (date + note, stops countdown).
- Public repair countdown uses fixed targets (`Critical: 3d`, `High: 7d`, `Medium: 14d`, `Low: 30d`) and flags past-due tickets as `Overdue`.
- Append-only `StatusHistory` on Hazard Details and Notification Log in Admin.
- **Done when:** Illegal transitions are blocked; every transition atomically records `StatusHistory`.

## Out of Scope

- SMS gateways, SMS OTP login, and `STOP` webhooks.
- Email SMTP notifications, Web Push, and PWA offline caching.
- Multi-report ticket merging (`HazardTicket` + `HazardReport`).
- PostGIS, EXIF stripping, AI severity scoring, and official DPWH/LGU integration.
