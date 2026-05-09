# SupplierConfiguration — Design Spec

**Date:** 2026-05-10  
**Status:** Approved

## Overview

Add a `SupplierConfiguration` entity that stores per-supplier dispatch configuration. Supports multiple configuration types (SFTP, EDI, and future types) using a JSON column for type-specific fields — avoiding nullable-column sprawl as new dispatch methods are added.

## Approach: JSON Column Hybrid

Single `SupplierConfigurations` table with:
- Relational columns for common/queryable fields (`SupplierId`, `ConfigurationType`)
- A `ConfigurationData` JSON column for type-specific fields (no schema change when adding new types)

## Model Layer

### `SupplierConfiguration` (EF Core entity)

| Property | Type | Notes |
|---|---|---|
| `Id` | `Guid` | PK |
| `SupplierId` | `string` | Links to `DispatchOrder.SupplierId` |
| `ConfigurationType` | `ConfigurationType` | Discriminator enum, stored as int |
| `ConfigurationData` | `string` | JSON-serialized type-specific config |

### `ConfigurationType` (enum)

```csharp
public enum ConfigurationType
{
    Sftp = 0,
    Edi = 1
}
```

### `SftpConfiguration` (POCO — serialized into ConfigurationData)

| Property | Type |
|---|---|
| `Host` | `string` |
| `Port` | `int` |
| `Username` | `string` |
| `Password` | `string` |
| `RemotePath` | `string` |

### `EdiConfiguration` (POCO — empty for now)

```csharp
public class EdiConfiguration { }
```

## Data Layer

Add to `ISupplierDispatcherData`:

```csharp
Task<SupplierConfiguration?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default);
Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default);
```

Implement in `SupplierDispatcherData` using `SupplierDispatcherDbContext`.

`SaveSupplierConfigurationAsync` is an **upsert**: insert if no record exists for `SupplierId`, update if one does.

## Services Layer

Add to `ISupplierDispatcherService`:

```csharp
Task<object?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default);
Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default);
```

`GetSupplierConfigurationAsync` fetches the raw entity, deserializes `ConfigurationData` into the correct typed POCO (`SftpConfiguration` or `EdiConfiguration`) based on `ConfigurationType`, and returns it as `object?`. Callers cast to the expected type.

Serialization uses `System.Text.Json` — no additional packages required.

## Database

New table: `SupplierConfigurations`  
Added via EF Core migration.

`ConfigurationData` column type: `text` (PostgreSQL).

## Adding Future Dispatch Types

1. Add value to `ConfigurationType` enum
2. Add new POCO class (e.g. `HttpWebhookConfiguration`)
3. Add deserialization case in service — **zero migration required**

## Files Touched

| File | Change |
|---|---|
| `Model/SupplierConfiguration.cs` | New — entity + enum + SftpConfiguration + EdiConfiguration |
| `Data/ISupplierDispatcherData.cs` | Add 2 methods |
| `Data/SupplierDispatcherData.cs` | Implement 2 methods |
| `Data/SupplierDispatcherDbContext.cs` | Add `DbSet<SupplierConfiguration>` |
| `Services/ISupplierDispatcherService.cs` | Add 2 methods |
| `Services/SupplierDispatcherService.cs` | Implement 2 methods with JSON deserialization |
| `Tests/SupplierDispatcherServiceTests.cs` | TDD tests for new service methods |
| Migration | New EF Core migration for `SupplierConfigurations` table |
