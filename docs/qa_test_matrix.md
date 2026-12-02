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
| `TC-AUTH-03` | Visitor Access Restriction | Visitor (not logged in) navigates to `/Hazards/Create` or `/Alerts` | Redirected to `/Identity/Account/Login` with return URL | `PENDING` |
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