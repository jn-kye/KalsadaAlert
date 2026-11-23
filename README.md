# KalsadaAlert

Crowdsourced road hazard mapping and in-app alert system built with ASP.NET Core MVC.

## Repository Structure

```text
KalsadaAlert/
├── docs/
│   ├── idea/
│   │   └── KalsadaAlert-FSD.pdf     # Functional Specification Document (v2.0)
│   ├── features.md                  # Product requirements and acceptance criteria
│   ├── system_design.md             # ASP.NET Core MVC architecture and core flows
│   ├── data_model.md                # EF Core entities, enums, and constraints
│   └── sprints.md                   # 6-sprint incremental build plan
├── .github/
│   └── pull_request_template.md     # PR checklist
├── CONTRIBUTING.md                  # Git workflow and team rules
└── .gitignore
```

## Tech Stack

- **Framework:** ASP.NET Core Web App (MVC)
- **Authentication:** ASP.NET Core Identity (`Citizen`, `Admin`)
- **Database:** SQL Server LocalDB / SQLite via Entity Framework Core
- **Frontend:** Razor Views, Bootstrap 5, Leaflet.js (OpenStreetMap)
- **Notifications:** Database-backed In-App Notifications (cost-free)

## Team

| Member | Role | Scope |
| :--- | :--- | :--- |
| John Kylle O. Colcol | Backend Lead | MVC/Identity setup, Controllers, Core Services, PR merges |
| Rc Fritz T. Clemente | Backend & Database | EF Core Models, DbContext, Migrations, Seed Data, Admin queries |
| John Lorenz D. Abarejo | Frontend & UI/UX | Layouts, Bootstrap 5 styling, Razor Views, Leaflet map UI |
| Louis Martin F. Aguilon | Frontend & QA | Forms, pin picker, filters/pagination, My Alerts/Reports, QA |

## Setup

```bash
git clone https://github.com/jn-kye/KalsadaAlert.git
cd KalsadaAlert
dotnet restore
dotnet ef database update
dotnet run
```
