# KalsadaAlert — Data Model & EF Core Schema

5 custom tables + standard ASP.NET Core Identity tables (`AspNetUsers`, `AspNetRoles`, etc.).

## 1. Entity-Relationship Diagram

```mermaid
erDiagram
    ApplicationUser ||--o{ Hazard : reports
    ApplicationUser ||--o{ Confirmation : confirms
    ApplicationUser ||--o{ AlertSubscription : subscribes
    ApplicationUser ||--o{ AlertLog : receives
    ApplicationUser ||--o{ StatusHistory : records
    Hazard ||--o{ Confirmation : has
    Hazard ||--o{ StatusHistory : tracks
    Hazard ||--o{ AlertLog : triggers

    ApplicationUser {
        string Id PK
        string Email
        string PhoneNumber
        string DisplayName
        datetime ConsentAt
        datetime CreatedAt
    }
    Hazard {
        int Id PK
        int HazardType
        int Severity
        double Latitude
        double Longitude
        string LocationNote
        string Description
        string PhotoPath
        int Status
        string ReporterId FK
        int ConfirmationCount
        string ResponsibleOffice
        datetime VerifiedAt
        datetime DueAt
        datetime RepairedAt
        string StaffNote
        datetime CreatedAt
        datetime UpdatedAt
    }
    Confirmation {
        int Id PK
        int HazardId FK
        string UserId FK
        datetime CreatedAt
    }
    AlertSubscription {
        int Id PK
        string UserId FK
        string Label
        double Latitude
        double Longitude
        int RadiusMeters
        bool IsActive
        datetime CreatedAt
    }
    AlertLog {
        int Id PK
        int HazardId FK
        string UserId FK
        int Channel
        string Message
        bool IsRead
        string DeliveryStatus
        datetime SentAt
    }
    StatusHistory {
        int Id PK
        int HazardId FK
        int FromStatus
        int ToStatus
        string ChangedById FK
        string Note
        datetime ChangedAt
    }
```

---

## 2. Enums (`Models/Enums.cs`)

```csharp
public enum HazardType
{
    OpenManhole = 1,
    DeepPothole = 2,
    CollapsedPavement = 3,
    BrokenSidewalk = 4
}

public enum HazardSeverity
{
    Low = 1,      // Target: 30 days
    Medium = 2,   // Target: 14 days
    High = 3,     // Target: 7 days
    Critical = 4  // Target: 3 days (triggers alerts)
}

public enum HazardStatus
{
    Reported = 1,
    Verified = 2,
    Forwarded = 3,
    Repaired = 4,
    Rejected = 5
}

public enum AlertChannel
{
    InApp = 1,
    Email = 2,
    SimulatedSMS = 3
}
```

---

## 3. Responsible Office Options (Fixed Dropdown)
No extra table needed for MVP — use a static list in code:
- `Barangay Hall`
- `City Engineering Office`
- `DPWH`

---

## 4. Key EF Core Constraints & Indexes (`OnModelCreating`)

| Table | Rule | EF Core Fluent API |
| :--- | :--- | :--- |
| `Confirmation` | Unique `(HazardId, UserId)` | `HasIndex(c => new { c.HazardId, c.UserId }).IsUnique()` |
| `AlertLog` | Unique `(HazardId, UserId, Channel)` | `HasIndex(a => new { a.HazardId, a.UserId, a.Channel }).IsUnique()` |
| `Hazard` | Filter/dashboard index | `HasIndex(h => new { h.Status, h.Severity, h.HazardType, h.CreatedAt })` |
| `Hazard`, `StatusHistory`, `AlertLog` | Preserve history | `OnDelete(DeleteBehavior.Restrict)` on user/hazard FKs |

---

## 5. Seed Data Plan (`Data/DbSeeder.cs`)
- **Roles:** `Citizen`, `Admin`
- **Demo Accounts:**
  - `admin@kalsadaalert.local` (`Admin`)
  - `citizen1@kalsadaalert.local`, `citizen2@kalsadaalert.local`, `citizen3@kalsadaalert.local` (`Citizen`)
- **Sample Hazards (PUP-Manila / Sta. Mesa coordinates ~`14.5979, 121.0108`):**
  - 6–8 realistic hazards across all 4 types and statuses (`Reported`, `Verified`, `Forwarded`, `Repaired`, plus 1 overdue `Critical` hazard) so the map, filters, and countdown look alive immediately.
