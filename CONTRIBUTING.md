# Contributing to KalsadaAlert

Quick ground rules so all four of us stay in sync without merge conflicts.

## Branch Naming
Create a branch from `main` for every task:
- `feat/<short-name>` — new feature (e.g. `feat/leaflet-map`, `feat/admin-dashboard`)
- `fix/<short-name>` — bug fix (e.g. `fix/upload-size-check`)
- `docs/<short-name>` — documentation updates

## Workflow
1. Sync `main`: `git checkout main && git pull origin main`
2. Create your branch: `git checkout -b feat/your-task`
3. Make small, clear commits (`git commit -m "Add Haversine 20m duplicate check"`)
4. Push & open a Pull Request into `main` (fill out the PR checklist).
5. Get a quick review from a teammate before merging.

## Rules to Avoid Headaches
- **Never commit secrets** (`appsettings.Development.json`, SMTP passwords) — use `dotnet user-secrets`.
- **Never commit uploaded test photos** (`wwwroot/uploads/*` is gitignored).
- **Coordinate EF Core migrations** with **Rc Fritz** before adding new migrations so we don't clash on `ApplicationDbContextModelSnapshot.cs`.
