# KalsadaAlert

**KalsadaAlert** is a crowdsourced road hazard mapping and alert web application built with **ASP.NET Core MVC**, **Entity Framework Core**, **ASP.NET Core Identity**, and **Leaflet.js**.

## Documentation
- 🎯 **Features / PRD:** [`docs/features.md`](docs/features.md)
- 📄 **Functional Specification Document (Word):** [`docs/KalsadaAlert-FSD-v2.docx`](docs/KalsadaAlert-FSD-v2.docx)
- 💡 **FSD Source (Markdown):** [`docs/idea/KalsadaAlert-FSD-v2.md`](docs/idea/KalsadaAlert-FSD-v2.md)
- 🏗️ **System Design & MVC Architecture:** [`docs/system_design.md`](docs/system_design.md)
- 🗄️ **Data Model & EF Core Schema:** [`docs/data_model.md`](docs/data_model.md)
- 📋 **Sprint Plan & Team Workflow:** [`docs/sprints.md`](docs/sprints.md)
- 🤝 **Contributing Guide:** [`CONTRIBUTING.md`](CONTRIBUTING.md)

## Core Features (MVP Scope)
- **Public Danger Map & List:** Interactive Leaflet.js map and filterable list of verified road hazards (Open Manhole, Deep Pothole, Collapsed Pavement, Broken Sidewalk).
- **Citizen Reporting & Duplicate Prevention:** Photo upload + map pin picker with a **~20 m nearby hazard warning** (C# Haversine) linking users to confirm existing hazards instead of creating duplicates.
- **Community Verification:** Citizens can tap **"I see this too"**; hazards auto-verify at **3 confirmations** (or via Staff/Admin approval).
- **Critical Hazard Alerts:** Users save up to 3 alert areas (100 m–1000 m). Verified **Critical** hazards trigger **In-App / Email alerts** and a **Simulated SMS Log** (zero-cost academic MVP).
- **Staff / Admin Dashboard & Repair Countdown:** Unified dashboard to Verify, Reject, Forward to a responsible office, and mark hazards `Repaired`, with a public repair countdown and append-only `StatusHistory`.

## Tech Stack
- **Framework:** ASP.NET Core Web App (Model-View-Controller)
- **Auth:** ASP.NET Core Identity (Email + Password, Roles: `Citizen`, `Admin`)
- **Database:** SQL Server LocalDB / SQLite via Entity Framework Core
- **Frontend:** Razor Views, Bootstrap 5, Leaflet.js (OpenStreetMap)

## Team & Roles
| Member | Role | Focus |
| :--- | :--- | :--- |
| **John Kylle O. Colcol** | Backend Lead | ASP.NET Core MVC & Identity setup, Controllers, Core Services (Verification, Haversine, Alerts, Uploads), Repo Management |
| **Rc Fritz T. Clemente** | Backend & Database | EF Core Models, `DbContext`, Migrations, Seed Data, Audit History & Admin Dashboard Queries |
| **John Lorenz D. Abarejo** | Frontend & UI/UX | UI/UX Design, Bootstrap 5 Layouts, Razor Views, Leaflet Map Styling |
| **Louis Martin F. Aguilon** | Frontend & QA/Testing | Interactive Forms, Map Pin Picker & Filter JS, Client-Side Validation, QA Testing & Docs |

## Getting Started (Once Scaffolded)
1. Clone the repository and create a feature branch (`git checkout -b feature/your-task`).
2. Run `dotnet restore` and `dotnet ef database update`.
3. Run `dotnet run` and open the local URL in your browser.
