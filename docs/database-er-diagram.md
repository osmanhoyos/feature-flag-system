# Database Entity-Relationship Diagram

Feature Flag System - SQL Server Schema

---

## ER Diagram (ASCII Art)

```
┌─────────────────────────┐
│    Environments         │
├─────────────────────────┤
│ PK  Id (uniqueidentifier)│
│     Name (nvarchar)     │
│ UQ  Key (nvarchar)      │◄────────────────┐
│     IsActive (bit)      │                 │
│     DisplayOrder (int)  │                 │
└─────────────────────────┘                 │
                                            │
                                            │ FK EnvironmentId
┌─────────────────────────────┐             │
│    FeatureFlags             │             │
├─────────────────────────────┤             │
│ PK  Id (uniqueidentifier)   │             │
│ UQ  Key (nvarchar)          │◄────┐       │
│     Name (nvarchar)         │     │       │
│     Description (nvarchar)  │     │       │
│     Type (nvarchar)         │     │       │
│     CreatedBy (nvarchar)    │     │       │
│     CreatedAt (datetime2)   │     │       │
│     UpdatedAt (datetime2)   │     │       │
│     IsDeleted (bit)         │     │       │
└─────────────────────────────┘     │       │
         △                          │       │
         │                          │       │
         │ FK FeatureFlagId         │       │
         │                          │       │
         │                          │       │
┌────────┴──────────────────────────┴───────┴────────┐
│       FlagEnvironmentSettings                      │
├────────────────────────────────────────────────────┤
│ PK  Id (uniqueidentifier)                          │
│ FK  FeatureFlagId (uniqueidentifier) ──────────────┤
│ FK  EnvironmentId (uniqueidentifier) ──────────────┤
│     IsEnabled (bit)                                │
│     RolloutPercentage (int, 0-100)                 │
│     TargetedUserIds (nvarchar, JSON array)         │
│     TargetedEmails (nvarchar, JSON array)          │
│     CreatedAt (datetime2)                          │
│     UpdatedAt (datetime2)                          │
│ UQ  (FeatureFlagId, EnvironmentId)                 │
└────────────────────────────────────────────────────┘


┌────────────────────────────────┐
│  FeatureFlagHistories          │
├────────────────────────────────┤
│ PK  Id (uniqueidentifier)      │
│ FK  FeatureFlagId              │─────┐
│     PropertyName (nvarchar)    │     │
│     OldValue (nvarchar)        │     │
│     NewValue (nvarchar)        │     │  Points to
│     ChangedBy (nvarchar)       │     │  FeatureFlags.Id
│     ChangedAt (datetime2)      │     │
│     Details (nvarchar)         │     │
└────────────────────────────────┘     │
                                       │
                                       │
                ┌──────────────────────┘
                │
                ▼
    (Reference to FeatureFlags)


┌─────────────────────────────┐
│    AuditLogs                │
├─────────────────────────────┤
│ PK  Id (uniqueidentifier)   │
│     EntityType (nvarchar)   │  ◄── "FeatureFlag", "Setting", etc.
│     EntityId (nvarchar)     │  ◄── Modified entity ID
│     Action (nvarchar)       │  ◄── "Create", "Update", "Delete"
│     UserName (nvarchar)     │
│     Timestamp (datetime2)   │
│     Changes (nvarchar)      │  ◄── JSON string with changes
└─────────────────────────────┘
  (Generic audit table, no direct FKs)


┌───────────────────────┐
│    Tags               │
├───────────────────────┤
│ PK  Id (uuid)         │
│     Name (nvarchar)   │◄────────┐
└───────────────────────┘         │
                                  │
                                  │ FK TagId
                          ┌───────┴────────┐
                          │                │
                          │                │ FK FeatureFlagId
    ┌─────────────────────┴──────────────────┴──────────┐
    │         FeatureFlagTags                            │
    │         (Many-to-Many join table)                  │
    ├────────────────────────────────────────────────────┤
    │ PK  Id (uniqueidentifier)                          │
    │ FK  FeatureFlagId (uniqueidentifier) ──────────────┼──┐
    │ FK  TagId (uniqueidentifier) ──────────────────────┘  │
    │     CreatedAt (datetime2)                             │
    │ UQ  (FeatureFlagId, TagId)                            │
    └───────────────────────────────────────────────────────┘
                                                              │
                                                              │
                                                              ▼
                                            (Points to FeatureFlags.Id)
```

---

## Detailed Relationships

### 1. **FeatureFlags** (Tabla principal)
- **Primary Key:** `Id` (GUID)
- **Unique:** `Key` (string identifier, ej: "new-checkout-flow")
- **Soft Delete:** `IsDeleted = 1` para borrado lógico
- **No tiene FK** - Es la entidad raíz

**Relaciones:**
- **1:N con FlagEnvironmentSettings** - Un flag tiene múltiples configuraciones (una por environment)
- **1:N con FeatureFlagHistories** - Un flag tiene múltiples entradas de historial
- **M:N con Tags** - Un flag puede tener múltiples tags (via FeatureFlagTags)

---

### 2. **Environments**
- **Primary Key:** `Id` (GUID)
- **Unique:** `Key` (string: "dev", "staging", "prod")
- **DisplayOrder:** Para ordenar en UI (1, 2, 3)

**Relaciones:**
- **1:N con FlagEnvironmentSettings** - Un environment tiene múltiples configuraciones de flags

---

### 3. **FlagEnvironmentSettings** (Tabla de configuración per-environment)
- **Primary Key:** `Id` (GUID)
- **Foreign Keys:**
  - `FeatureFlagId` → `FeatureFlags.Id` (ON DELETE CASCADE)
  - `EnvironmentId` → `Environments.Id` (ON DELETE CASCADE)
- **Unique Constraint:** `(FeatureFlagId, EnvironmentId)` - Solo 1 config por flag/env

**Columnas importantes:**
- `IsEnabled`: Flag activo/inactivo en ese environment
- `RolloutPercentage`: 0-100, para gradual rollout
- `TargetedUserIds`: JSON array de user IDs (ej: `["user-123", "user-456"]`)
- `TargetedEmails`: JSON array de emails

**Ejemplo de datos:**
```
FlagId = "abc-123"
EnvironmentId = "dev-id"  → IsEnabled = true,  RolloutPercentage = 100
EnvironmentId = "staging-id" → IsEnabled = true,  RolloutPercentage = 50
EnvironmentId = "prod-id" → IsEnabled = false, RolloutPercentage = 0
```

---

### 4. **FeatureFlagHistories** (Historial de cambios)
- **Primary Key:** `Id` (GUID)
- **Foreign Key:** `FeatureFlagId` → `FeatureFlags.Id`
- **Tracking level:** Property-level (cada cambio de propiedad = 1 fila)

**Columnas:**
- `PropertyName`: Ej. "Name", "IsEnabled", "RolloutPercentage"
- `OldValue` / `NewValue`: Valores antes/después
- `ChangedBy`: Usuario que hizo el cambio
- `ChangedAt`: Timestamp del cambio
- `Details`: Info adicional (opcional)

**Ejemplo:**
```
FlagId = "abc-123"
PropertyName = "Name"
OldValue = "Old Name"
NewValue = "New Name"
ChangedBy = "admin@example.com"
ChangedAt = "2026-02-10T20:00:00Z"
```

---

### 5. **AuditLogs** (Auditoría global del sistema)
- **Primary Key:** `Id` (GUID)
- **Sin FK directas** - Es una tabla de auditoría genérica
- **EntityType:** String que indica el tipo ("FeatureFlag", "FlagEnvironmentSetting", etc.)
- **EntityId:** String con el ID de la entidad afectada
- **Action:** "Create", "Update", "Delete"
- **Changes:** JSON con el snapshot de cambios completos

**Diferencia con FeatureFlagHistories:**
- **AuditLogs:** Auditoría global de TODO el sistema (cualquier entidad)
- **FeatureFlagHistories:** Específico para cambios en flags (property-level tracking)

**Generación automática:**
- Se genera via `AuditInterceptor` en EF Core
- Captura TODOS los cambios antes de SaveChanges()

---

### 6. **Tags** (Organización y categorización)
- **Primary Key:** `Id` (GUID)
- **Name:** "frontend", "backend", "experimental", "deprecated", etc.
- **Sin FK** - Tabla independiente

**Relaciones:**
- **M:N con FeatureFlags** via tabla join `FeatureFlagTags`

---

### 7. **FeatureFlagTags** (Many-to-Many join table)
- **Primary Key:** `Id` (GUID)
- **Foreign Keys:**
  - `FeatureFlagId` → `FeatureFlags.Id`
  - `TagId` → `Tags.Id`
- **Unique Constraint:** `(FeatureFlagId, TagId)` - No duplicados

**Ejemplo:**
```
FlagId = "checkout-flow"  + TagId = "frontend"
FlagId = "checkout-flow"  + TagId = "experimental"
FlagId = "new-api"        + TagId = "backend"
```

---

## Important Indexes

```sql
-- Performance for common queries

-- FlagEnvironmentSettings
CREATE INDEX IX_FlagEnvSettings_FlagId ON FlagEnvironmentSettings(FeatureFlagId);
CREATE INDEX IX_FlagEnvSettings_EnvId ON FlagEnvironmentSettings(EnvironmentId);

-- FeatureFlagHistories
CREATE INDEX IX_FlagHistory_FlagId ON FeatureFlagHistories(FeatureFlagId);
CREATE INDEX IX_FlagHistory_ChangedAt ON FeatureFlagHistories(ChangedAt DESC);

-- AuditLogs
CREATE INDEX IX_AuditLogs_EntityType ON AuditLogs(EntityType);
CREATE INDEX IX_AuditLogs_Timestamp ON AuditLogs(Timestamp DESC);

-- FeatureFlagTags
CREATE INDEX IX_FlagTags_FlagId ON FeatureFlagTags(FeatureFlagId);
CREATE INDEX IX_FlagTags_TagId ON FeatureFlagTags(TagId);
```

---

## Common Queries

### 1. Get all flags with their settings for an environment
```sql
SELECT 
    ff.Id, ff.Key, ff.Name, ff.Type,
    fes.IsEnabled, fes.RolloutPercentage,
    fes.TargetedUserIds, fes.TargetedEmails
FROM FeatureFlags ff
LEFT JOIN FlagEnvironmentSettings fes ON ff.Id = fes.FeatureFlagId
INNER JOIN Environments e ON fes.EnvironmentId = e.Id
WHERE e.Key = 'prod'
  AND ff.IsDeleted = 0;
```

### 2. Complete history of a flag
```sql
SELECT 
    PropertyName, OldValue, NewValue, ChangedBy, ChangedAt
FROM FeatureFlagHistories
WHERE FeatureFlagId = 'abc-123-flag-id'
ORDER BY ChangedAt DESC;
```

### 3. Flags with a specific tag
```sql
SELECT ff.*
FROM FeatureFlags ff
INNER JOIN FeatureFlagTags fft ON ff.Id = fft.FeatureFlagId
INNER JOIN Tags t ON fft.TagId = t.Id
WHERE t.Name = 'frontend'
  AND ff.IsDeleted = 0;
```

---

## Technical Notes

### Soft Delete
- `FeatureFlags.IsDeleted = 1` for logical deletion
- Flags are never physically deleted
- EF Core Query Filter automatically applies `WHERE IsDeleted = 0`

### Timestamps
- `CreatedAt`: Set only once when creating
- `UpdatedAt`: Automatically updated on each change (via EF Core)
- NO triggers, everything handled by code

### JSON Columns
- `TargetedUserIds` and `TargetedEmails`: Stored as JSON strings
- Example: `'["user1", "user2", "user3"]'`
- Parsed in code using `JsonHelper.ParseJsonArrayOrNull()`

### Cascade Delete
- Delete a Flag → Automatically deletes its Settings and Tags
- Delete an Environment → Deletes its associated Settings
- History and AuditLogs entries are **NOT** deleted (preserved)

---

## Total: 7 Tables

1. **FeatureFlags** - Main entity
2. **Environments** - dev, staging, prod
3. **FlagEnvironmentSettings** - Per-environment config (most queried)
4. **FeatureFlagHistories** - Property-level changes
5. **AuditLogs** - Global system audit
6. **Tags** - Categorization
7. **FeatureFlagTags** - M:N join table

---

_Last updated: 2026-02-10_
_Based on V1_Initial_Schema.sql and EF Core entities_
