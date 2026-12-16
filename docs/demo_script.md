# KalsadaAlert — Live Demo Walkthrough Script

**Target Duration:** 5–7 minutes  
**Pre-Demo Reset (Fresh Seeded State):**  
Stop the app, delete `kalsadaalert.db` (and any test files in `wwwroot/uploads/` except `.gitkeep`), then run:
```bash
dotnet ef database update
dotnet run
```
Open `http://localhost:5290` in a clean browser window.

---

## Demo Accounts (from `DbSeeder.cs`)

| Role | Email | Password | Use in Demo |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@kalsadaalert.local` | `Admin123!` | Admin KPIs, Forward, Mark Repaired, Logs |
| **Citizen 1** | `citizen1@kalsadaalert.local` | `Citizen123!` | Alert pin setup, confirming hazards, receiving Critical alert |
| **Citizen 2** | `citizen2@kalsadaalert.local` | `Citizen123!` | Submitting new report + 20m duplicate demo |
| **Citizen 3** | `citizen3@kalsadaalert.local` | `Citizen123!` | 2nd community confirmation |

---

## Scene 1: Public Map, Filters & Privacy (Visitor View)
1. Start logged out on **`/` (Map)**.
   - Point out PUP-Manila (`14.5979, 121.0108`) with color-coded severity pins (`Critical` Red, `High` Orange, `Medium` Yellow).
   - Note that `Reported` (unverified) and `Rejected` (PNR Sta. Mesa) hazards stay hidden from visitors.
2. Click a pin popup $\rightarrow$ **View Details** (`/Hazards/Details/1`).
   - Show the red **OVERDUE** countdown banner, `"Reported by a resident"` (email privacy!), and vertical `StatusHistory` timeline.
3. Click **Browse Hazards** (`/Home/List`) and filter by `Critical` or search `"Pureza"`.

---

## Scene 2: Citizen Onboarding & Alert Pin Setup
1. Click **Register** to show the RA 10173 Data Privacy consent checkbox + optional `DisplayName`, then click **Login** and sign in as **`citizen1@kalsadaalert.local`**.
2. Toggle **Show Unverified Reports** ON in the `/` Map view $\rightarrow$ highlight the dashed-outline `Reported` hazard at **Hipodromo St., Sta. Mesa**.
3. Open **My Alerts** (`/Alerts`):
   - Click the map around PUP-Manila, drag the radius slider (`100m–1000m`) to `800 m`, label it `PUP Campus`, and click **Save Alert Area** (`1 / 3 slots used`).

---

## Scene 3: Hazard Reporting & ~20m Duplicate Warning
1. Log out and sign in as **`citizen2@kalsadaalert.local`**.
2. Click **Report Hazards** (`/Hazards/Create`):
   - Point out the safety & privacy reminder banner and live photo preview.
   - Select **Open Manhole** + **Critical**, click right on **PUP Main Gate** (`14.5979, 121.0108`), attach a photo, and click **Submit Report**.
   - **Highlight:** Server detects seeded Report #1 within 20m and shows **"Similar report found ~Xm away"** with **View Existing Report** and the override checkbox.
3. Now change **Hazard Type** to **Broken Sidewalk** (still **Critical**), drop the pin near PUP Lagoon, attach a photo, and submit $\rightarrow$ saves cleanly as `Reported`!

---

## Scene 4: Community Verification & Critical Alert Trigger
1. Log out and sign in as **`citizen1@kalsadaalert.local`**.
2. Open the seeded **Hipodromo St.** hazard (`/Hazards/Details/5`, currently `2 / 3 confirmations`).
   - Click **I see this too** $\rightarrow$ counter reaches `3`, status automatically transitions to **`Verified`**, repair countdown starts (`7 days`), and `System (Auto-Verified)` is logged in `StatusHistory`.
3. *(Optional for Critical Alert live trigger:)* Confirm the newly created `Critical` **Broken Sidewalk** with 3 accounts (`citizen1`, `citizen3`, `admin`), then sign back in as **`citizen1`** $\rightarrow$ show the red unread badge `1` in the navbar and open **My Alerts** to click **Mark as Read**!

---

## Scene 5: Admin Dashboard, Status Transitions & Audit Trail
1. Log out and sign in as **`admin@kalsadaalert.local`**.
2. Click **Admin Dashboard** (`/Admin`):
   - Show the 5 KPI cards (`Reported`, `Verified`, `Forwarded`, `Overdue`, `Repaired`).
   - Open a `Reported` or `Verified` ticket $\rightarrow$ demonstrate **Forward** (e.g., to `DPWH` or `City Engineering Office`), **Reject** (showing required reason validation), and **Mark Repaired** (showing countdown stops).
   - Open the hazard's **Details** page to verify the complete append-only `StatusHistory` trail, then open **Notifications Log** in Admin!