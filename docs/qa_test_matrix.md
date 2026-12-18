# KalsadaAlert — QA Test Matrix

Comprehensive test matrix covering all functional requirements, security rules, and edge cases.

**Tester:** Louis Martin F. Aguilon (Frontend & QA)  
**Status Legend:**  
- `PASS`: Tested and working as expected  
- `FAIL`: Bug found (needs fix)  
- `PENDING`: Waiting for feature implementation / not yet tested  

---

## F1: Authentication & Role-Based Access Control (RBAC)

| Test ID | Scenario | Preconditions / Input | Expected Result | Status |
| :--- | :--- | :--- | :--- | :--- |
| `TC-AUTH-01` | Registration without Data Privacy Consent | Checkbox unchecked, valid email & password | Form submission is blocked; client-side/server error prompts user to accept privacy consent | `PASS` |
| `TC-AUTH-02` | Successful Citizen Registration | Checkbox checked, valid email, password, optional DisplayName | Account created, default role `Citizen` assigned, redirected to home page logged in | `PASS` |
| `TC-AUTH-03` | Visitor Access Restriction | Visitor (not logged in) navigates to `/Hazards/Create` or `/Alerts` | Redirected to `/Identity/Account/Login` with return URL | `PASS` |
| `TC-AUTH-04` | Citizen Admin Access Restriction | Logged-in user with `Citizen` role tries to access `/Admin` | Returns `403 Forbidden` / Access Denied | `PASS` |
| `TC-AUTH-05` | Admin Access | User logged in with `Admin` role navigates to `/Admin` | Successfully loads Admin Dashboard | `PASS` |

---

## Base Navigation & Responsive Layout (Task 1.3)

| Test ID | Scenario | Preconditions / Input | Expected Result | Status |
| :--- | :--- | :--- | :--- | :--- |
| `TC-NAV-01` | Visitor Navbar Visibility | Visitor (not logged in) views homepage | Displays Map, Browse Hazards, Login, Register. Hides Citizen & Admin links | `PASS` |
| `TC-NAV-02` | Citizen Navbar Visibility | Logged in as `Citizen` | Displays Report Hazards, My Reports, My Alerts (with unread badge). Hides Admin Dashboard | `PASS` |
| `TC-NAV-03` | Admin Navbar Visibility | Logged in as `Admin` | Displays Admin Dashboard. Hides Citizen links | `PASS` |
| `TC-NAV-04` | Mobile Navbar Toggler | View page on viewport width < 992px | Hamburger toggler button appears and toggles `#mainNav` menu cleanly | `PASS` |

---

## F2: Centralized Hazard Reporting, File Upload & List

| Test ID | Scenario | Preconditions / Input | Expected Result | Status |
| :--- | :--- | :--- | :--- | :--- |
| `TC-REP-01` | Valid Hazard Report & Photo Upload | Logged-in Citizen submits valid type, severity, coordinates (`14.5979, 121.0108`), and valid `.jpg`/`.png` <= 5 MB | Report saves as `Reported`, photo saves with GUID filename in `wwwroot/uploads` | `PASS` |
| `TC-REP-02` | Client-Side Photo Preview | Select a valid image file in `/Hazards/Create` | Thumbnail preview renders immediately before submission | `PASS` |
| `TC-REP-03` | Invalid File Extension / Fake Image Upload | Upload `.txt`/`.pdf`/`.exe` or a `.txt` file renamed to `.jpg` | Rejected by `FileUploadService` with validation error; nothing saved to `wwwroot/uploads` | `PASS` |
| `TC-REP-04` | File Size Exceeds 5 MB | Upload image file > 5 MB | Rejected with *"Photo size must not exceed 5 MB."* error | `PASS` |
| `TC-REP-05` | Missing Coordinates / Required Fields | Submit `/Hazards/Create` without Latitude, Longitude, or Photo | Form submission blocked with field validation errors | `PASS` |
| `TC-REP-06` | Citizen Withdraws Own Unconfirmed Report | On `/Hazards/MyReports`, click Withdraw on a `Reported` hazard with `0` confirmations and confirm modal | Status changes to `Rejected` with success banner | `PASS` |
| `TC-REP-07` | Withdraw Blocked After Confirmations | Log in as `citizen2@kalsadaalert.local` and view `/Hazards/MyReports` (seeded report with 2 confirmations) | Withdraw button is disabled; cannot withdraw confirmed report | `PASS` |
| `TC-REP-08` | Reporter Email Privacy (Details & List) | View hazard in `/Home/List` and `/Hazards/Details/{id}` | Displays `"Reported by a resident"`; reporter email never exposed | `PASS` |
| `TC-REP-09` | Public List Filters, Search & Pagination | Filter `/Home/List` by Type, Severity, Status, or landmark search | Results filter accurately; `Rejected` hazards never appear publicly | `PASS` |

---

## F3: Interactive Map & 20m Duplicate Detection

| Test ID | Scenario | Preconditions / Input | Expected Result | Status |
| :--- | :--- | :--- | :--- | :--- |
| `TC-MAP-01` | Public Map Visibility | Visitor views `/Home/Index` (`HomeController.Index` + `map-viewer.js`) | Leaflet map centered on PUP-Manila (`14.5979, 121.0108`, zoom 16) displays `Verified` and `Forwarded` pins color-coded by severity; `Rejected` never shown | `PASS` |
| `TC-MAP-02` | Map Pin Popup & Details Link | Click/inspect marker popup definition in `map-viewer.js` and target `/Hazards/Details/{id}` | Popup displays photo, hazard type, severity, status, and working link to `/Hazards/Details/{id}` (`200 OK`) | `PASS` |
| `TC-MAP-03` | `/Home/MapPins` JSON Privacy & Filter | `GET /Home/MapPins` (anonymous vs authenticated `?showUnverified=true`) | Returns `200` JSON with zero reporter emails or user IDs; anonymous sees only `Verified`/`Forwarded`; authenticated with `showUnverified=true` includes `Reported` | `PASS` |
| `TC-MAP-04` | Interactive Pin Picker on Create | Open `/Hazards/Create` with `map-picker.js` | Leaflet picker `#hazardPickerMap` populates `Latitude`/`Longitude` on click/drag and preserves coordinates on form reload | `PASS` |
| `TC-MAP-05` | 20m Duplicate Warning Banner | Submit same `HazardType` (`OpenManhole`) within 20m (`14.5979, 121.0108`) | Halts save (`200 OK`); renders *"Similar report found ~Xm away"*, *"View Existing Report"* link, and `ConfirmDuplicateOverride` checkbox | `PASS` |
| `TC-MAP-06` | Duplicate Override Submission | Submit same `HazardType` within 20m with `ConfirmDuplicateOverride=true` | Bypasses duplicate halt, saves hazard, and redirects (`302`) to `/Hazards/Details/{id}` | `PASS` |
| `TC-MAP-07` | Different Type at Same Location | Submit different `HazardType` (`BrokenSidewalk`) at `14.5979, 121.0108` | No duplicate warning triggered; saves and redirects (`302`) to `/Hazards/Details/{id}` | `PASS` |

---

## F4: Community Verification, Status History & Repair Countdown

| Test ID | Scenario | Preconditions / Input | Expected Result | Status |
| :--- | :--- | :--- | :--- | :--- |
| `TC-VER-01` | Visitor Confirm Restriction | Visitor (logged out) views `/Hazards/Details/{id}` | Shows *"Log in to confirm this hazard"* button linking to Login; `POST /Hazards/Confirm/{id}` redirects to Login | `PASS` |
| `TC-VER-02` | Self-Confirmation Blocked | Reporter (`citizen2@kalsadaalert.local`) views own report `/Hazards/Details/5` | Button displays disabled *"Your Report (Cannot Self-Confirm)"*; `ConfirmAsync` rejects self-confirm | `PASS` |
| `TC-VER-03` | Community Confirm & Auto-Verify at 3 | `citizen1@kalsadaalert.local` clicks *"I see this too"* on `/Hazards/Details/5` (at 2 confirmations) | Counter becomes `3`, status changes to `Verified`, `VerifiedAt`/`DueAt` set (+7d for High), `StatusHistory` records `System (Auto-Verified)` | `PASS` |
| `TC-VER-04` | Duplicate Confirmation Blocked | Same user (`citizen1`) reloads `/Hazards/Details/5` or repeats `POST /Hazards/Confirm/5` | Button shows disabled *"Confirmed (✓)"*; duplicate `(HazardId, UserId)` confirmation rejected | `PASS` |
| `TC-VER-05` | Countdown, Overdue & Repaired Banners | View Details for `/Hazards/Details/1` (Overdue), `/3` (Active), `/6` (Repaired) | `#1` shows red **OVERDUE** banner, `#3` shows remaining days/hours countdown, `#6` shows green **Repaired** banner + vertical `StatusHistory` timeline | `PASS` |
| `TC-VER-06` | Unverified Reports Toggle (Map & List) | Toggle *"Show Unverified Reports"* on `/` and `/Home/List` (Visitor vs Citizen) | Hidden for visitors; toggling ON/OFF as Citizen dynamically shows/hides `Reported` hazards | `PASS` |

---

## F5: In-App Critical Hazard Notifications & Alert Pins

| Test ID | Scenario | Preconditions / Input | Expected Result | Status |
| :--- | :--- | :--- | :--- | :--- |
| `TC-NOTIF-01` | Create Alert Pin & Radius Slider | Citizen visits `/Alerts`, clicks map, drags radius slider (`100m–1000m`), enters label, clicks Save | Circle resizes dynamically on map; pin saves, refreshes list, and shows `1 / 3 slots used` | `PASS` |
| `TC-NOTIF-02` | Alert Pin Limit (Max 3) | Citizen saves 3 alert pins | Slots show `3 / 3 slots used`; form is replaced with max-limit notice (and `NotificationService` rejects a 4th pin) | `PASS` |
| `TC-NOTIF-03` | Delete Alert Pin | Citizen clicks **Delete** on a saved pin and confirms | Pin is removed from list and map; slot count decrements (`2 / 3 slots used`) | `PASS` |
| `TC-NOTIF-04` | Critical Hazard Alert Dispatch & Badge | Citizen1 has active pin within range of a `Critical` `Reported` hazard; 2 other citizens confirm it (`citizen2` + `citizen3` -> `Verified`) | `AlertNotification` created for Citizen1 (*"Critical Hazard Verified within Xm..."*); navbar `#unread-alerts-badge` displays `1` | `PASS` |
| `TC-NOTIF-05` | Non-Critical Hazard Suppression | Non-Critical (`High`/`Medium`/`Low`) hazard within pin range auto-verifies to `Verified` | Zero `AlertNotification` records created for subscribers | `PASS` |
| `TC-NOTIF-06` | Mark Notification As Read | Citizen1 opens `/Alerts` and clicks **Mark as Read** on unread notification | Unread highlight & `New` badge clear smoothly; `/Alerts/UnreadCount` and navbar badge drop to `0` | `PASS` |

---

## F6: Admin Dashboard, Workflow Transitions & Notification Audit Log

| Test ID | Scenario | Preconditions / Input | Expected Result | Status |
| :--- | :--- | :--- | :--- | :--- |
| `TC-ADM-01` | Admin KPI Counters & Filters | Admin opens `/Admin/Dashboard` and applies Status, Severity, and `Only overdue hazards` filters | KPI cards (`Reported`, `Verified`, `Forwarded`, `Overdue`, `Repaired`) match database counts; filters narrow table accurately | `PASS` |
| `TC-ADM-02` | Admin Approve & Critical Dispatch | Admin clicks **Approve** on a `Reported` hazard (including a `Critical` one near a subscriber pin) | Status becomes `Verified`, `VerifiedAt`/`DueAt` set, `StatusHistory` logs `"Approved by admin"`, and `Critical` triggers alert dispatch | `PASS` |
| `TC-ADM-03` | Admin Reject (Reason Required & Guard) | Submit empty rejection reason; submit valid reason; attempt to reject a `Repaired` hazard | Empty reason blocked; valid reason sets `Rejected` + `StaffNote` + `StatusHistory`; rejecting a `Repaired` hazard is blocked | `PASS` |
| `TC-ADM-04` | Admin Forward to LGU Office | Forward a `Verified` hazard to `DPWH` (and test invalid office name) | Invalid office rejected; valid office updates status to `Forwarded`, sets `ResponsibleOffice`, and logs `StatusHistory` | `PASS` |
| `TC-ADM-05` | Admin Mark Repaired (Stops Countdown) | Mark a `Verified`/`Forwarded` hazard as `Repaired` with completion note | Status becomes `Repaired`, `RepairedAt` set, overdue/countdown stops, `StatusHistory` logs completion note | `PASS` |
| `TC-ADM-06` | Admin Notification Audit Log | Admin opens `/Admin/Notifications` after alerts are dispatched | Displays dispatched alerts with recipient display name (no email), message, Read/Unread badge, and `View Hazard` link | `PASS` |