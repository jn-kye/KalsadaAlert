# Data Model

5 custom tables + standard ASP.NET Core Identity tables (`AspNetUsers`, `AspNetRoles`, etc.).

## Entities Overview

```text
ApplicationDbContext/
├── ApplicationUser                  # IdentityUser + DisplayName, ConsentAt, CreatedAt
├── Hazard                           # Core road hazard ticket, coordinates, status, countdown dates
├── Confirmation                     # "I see this too" record — unique (HazardId, UserId)
├── AlertSubscription                # Saved alert pin and radius (100m-1000m, max 3/user)
├── AlertNotification                # In-app Critical hazard alert — unique (HazardId, UserId)
└── StatusHistory                    # Append-only status transition audit log
```

## Schema

| Entity | Key Columns |
| :--- | :--- |
| `ApplicationUser` | `Id (PK)`, `Email`, `DisplayName?`, `ConsentAt`, `CreatedAt` |
| `Hazard` | `Id (PK)`, `HazardType`, `Severity`, `Latitude`, `Longitude`, `LocationNote?`, `Description?`, `PhotoPath`, `Status`, `ReporterId (FK)`, `ConfirmationCount`, `ResponsibleOffice?`, `VerifiedAt?`, `DueAt?`, `RepairedAt?`, `StaffNote?`, `CreatedAt`, `UpdatedAt` |
| `Confirmation` | `Id (PK)`, `HazardId (FK)`, `UserId (FK)`, `CreatedAt` |
| `AlertSubscription` | `Id (PK)`, `UserId (FK)`, `Label`, `Latitude`, `Longitude`, `RadiusMeters`, `IsActive`, `CreatedAt` |
| `AlertNotification` | `Id (PK)`, `HazardId (FK)`, `UserId (FK)`, `Message`, `IsRead`, `CreatedAt` |
| `StatusHistory` | `Id (PK)`, `HazardId (FK)`, `FromStatus`, `ToStatus`, `ChangedById? (FK)`, `Note?`, `ChangedAt` |

## Enums (`Models/Enums.cs`)

```csharp
public enum HazardType     { OpenManhole = 1, DeepPothole = 2, CollapsedPavement = 3, BrokenSidewalk = 4 }
public enum HazardSeverity { Low = 1, Medium = 2, High = 3, Critical = 4 }
public enum HazardStatus   { Reported = 1, Verified = 2, Forwarded = 3, Repaired = 4, Rejected = 5 }
```

Fixed `ResponsibleOffice` options: `Barangay Hall`, `City Engineering Office`, `DPWH`.

## Constraints & Indexes (`OnModelCreating`)

| Table | Rule | Configuration |
| :--- | :--- | :--- |
| `Confirmation` | 1 confirm per user/hazard | `HasIndex(c => new { c.HazardId, c.UserId }).IsUnique()` |
| `AlertNotification` | 1 alert per user/hazard | `HasIndex(n => new { n.HazardId, n.UserId }).IsUnique()` |
| `Hazard` | Filter/dashboard index | `HasIndex(h => new { h.Status, h.Severity, h.HazardType, h.CreatedAt })` |
| `Hazard`, `StatusHistory`, `AlertNotification` | Preserve audit records | `OnDelete(DeleteBehavior.Restrict)` |

## Seed Data (`Data/DbSeeder.cs`)

- Roles: `Citizen`, `Admin`
- Accounts: `admin@kalsadaalert.local`, `citizen1..3@kalsadaalert.local`
- Sample hazards: 6–8 entries around PUP-Manila (`14.5979, 121.0108`) across all 4 types and statuses, including 1 overdue `Critical` hazard.
