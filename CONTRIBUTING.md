# Contributing

## Branch Naming

```text
branches/
├── feat/<name>                      # New feature (e.g. feat/leaflet-map)
├── fix/<name>                       # Bug fix (e.g. fix/upload-validation)
└── docs/<name>                      # Documentation updates
```

## Workflow

1. Sync `main`: `git checkout main && git pull origin main`
2. Branch off `main`: `git checkout -b feat/your-task`
3. Commit small, focused changes and push your branch.
4. Open a Pull Request into `main` using the PR checklist and get a teammate review before merging.

## Ground Rules

- Do not push directly to `main` once coding starts.
- Do not commit secrets (`appsettings.Development.json`) or uploaded test images (`wwwroot/uploads/*`).
- Coordinate EF Core migrations with **Rc Fritz** before adding new migrations to avoid snapshot conflicts.
