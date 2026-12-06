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
| `TC-AUTH-04` | Citizen Admin Access Restriction | Logged-in user with `Citizen` role tries to access `/Admin` | Returns `403 Forbidden` / Access Denied | `PENDING` |
| `TC-AUTH-05` | Admin Access | User logged in with `Admin` role navigates to `/Admin` | Successfully loads Admin Dashboard | `PENDING` |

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
| `TC-REP-08` | Reporter Email Privacy (Details & List) | View hazard in `/Home/List` and `/Hazards/Details/{id}` | Displays `"Reported by a resident"`; reporter email never exposed | `PENDING` |
| `TC-REP-09` | Public List Filters, Search & Pagination | Filter `/Home/List` by Type, Severity, Status, or landmark search | Results filter accurately; `Rejected` hazards never appear publicly | `PENDING` |