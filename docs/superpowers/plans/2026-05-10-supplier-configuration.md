# SupplierConfiguration Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a `SupplierConfiguration` entity that stores per-supplier SFTP/EDI dispatch configuration using a JSON column, wired through Data → Services layers with TDD.

**Architecture:** `SupplierConfigurations` table holds common columns (`SupplierId`, `ConfigurationType`) plus a `ConfigurationData` JSON text column. The Service layer deserializes the JSON into the correct typed POCO (`SftpConfiguration` or `EdiConfiguration`) based on the discriminator. Adding future dispatch types requires no migration.

**Tech Stack:** .NET 10, EF Core 10, System.Text.Json (built-in), NSubstitute, xUnit v3.

**All commands run from:** `f:\git\UpFront\Dispatcher\UpFront.Supplier.Dispatcher\`

---

## File Map

| File | Change |
|------|--------|
| `UpFront.Supplier.Dispatcher.Model/SupplierConfiguration.cs` | Create — entity, enum, SftpConfiguration, EdiConfiguration |
| `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherDbContext.cs` | Add `DbSet<SupplierConfiguration>` |
| `UpFront.Supplier.Dispatcher.Data/ISupplierDispatcherData.cs` | Add 2 method signatures |
| `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs` | Implement 2 methods |
| `UpFront.Supplier.Dispatcher.Services/ISupplierDispatcherService.cs` | Add 2 method signatures |
| `UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs` | Add stubs → implement |
| `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs` | Add 4 new test methods |

---

### Task 1: Add Model classes

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Model/SupplierConfiguration.cs`

- [ ] **Step 1: Create SupplierConfiguration.cs**

```csharp
// UpFront.Supplier.Dispatcher.Model/SupplierConfiguration.cs
namespace UpFront.Supplier.Dispatcher.Model;

public class SupplierConfiguration
{
    public Guid Id { get; set; }
    public string SupplierId { get; set; } = string.Empty;
    public ConfigurationType ConfigurationType { get; set; }
    public string ConfigurationData { get; set; } = string.Empty;
}

public enum ConfigurationType
{
    Sftp = 0,
    Edi = 1
}

public class SftpConfiguration
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string RemotePath { get; set; } = string.Empty;
}

public class EdiConfiguration { }
```

- [ ] **Step 2: Build Model project**

```powershell
dotnet build UpFront.Supplier.Dispatcher.Model
```
Expected: `Build succeeded. 0 Error(s)`

- [ ] **Step 3: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Model/SupplierConfiguration.cs
git commit -m "feat: add SupplierConfiguration entity, ConfigurationType enum, SftpConfiguration, EdiConfiguration"
```

---

### Task 2: Update DbContext, interfaces, and add stubs

**Files:**
- Modify: `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherDbContext.cs`
- Modify: `UpFront.Supplier.Dispatcher.Data/ISupplierDispatcherData.cs`
- Modify: `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs`
- Modify: `UpFront.Supplier.Dispatcher.Services/ISupplierDispatcherService.cs`
- Modify: `UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs`

- [ ] **Step 1: Add DbSet to DbContext**

Replace the full content of `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherDbContext.cs`:

```csharp
namespace UpFront.Supplier.Dispatcher.Data;

using Microsoft.EntityFrameworkCore;
using UpFront.Supplier.Dispatcher.Model;

public class SupplierDispatcherDbContext : DbContext
{
    public SupplierDispatcherDbContext(DbContextOptions<SupplierDispatcherDbContext> options) : base(options) { }

    public DbSet<DispatchOrder> DispatchOrders => Set<DispatchOrder>();
    public DbSet<SupplierConfiguration> SupplierConfigurations => Set<SupplierConfiguration>();
}
```

- [ ] **Step 2: Add methods to ISupplierDispatcherData**

Replace the full content of `UpFront.Supplier.Dispatcher.Data/ISupplierDispatcherData.cs`:

```csharp
namespace UpFront.Supplier.Dispatcher.Data;

using UpFront.Supplier.Dispatcher.Model;

public interface ISupplierDispatcherData
{
    Task<DispatchOrder> CreateAsync(DispatchOrder order, CancellationToken ct = default);
    Task<DispatchOrder?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<DispatchOrder> UpdateAsync(DispatchOrder order, CancellationToken ct = default);
    Task<SupplierConfiguration?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default);
    Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default);
}
```

- [ ] **Step 3: Add stub implementations to SupplierDispatcherData**

Add these two methods to the bottom of the `SupplierDispatcherData` class (before the closing `}`):

```csharp
    public Task<SupplierConfiguration?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default) =>
        throw new NotImplementedException();
```

- [ ] **Step 4: Add methods to ISupplierDispatcherService**

Replace the full content of `UpFront.Supplier.Dispatcher.Services/ISupplierDispatcherService.cs`:

```csharp
namespace UpFront.Supplier.Dispatcher.Services;

using UpFront.Supplier.Dispatcher.Model;

public interface ISupplierDispatcherService
{
    Task<DispatchOrder> DispatchAsync(string supplierId, string orderId, CancellationToken ct = default);
    Task<DispatchOrder?> GetDispatchOrderAsync(Guid dispatchId, CancellationToken ct = default);
    Task<object?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default);
    Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default);
}
```

- [ ] **Step 5: Add stub implementations to SupplierDispatcherService**

Replace the full content of `UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs`:

```csharp
namespace UpFront.Supplier.Dispatcher.Services;

using System.Text.Json;
using UpFront.Supplier.Dispatcher.Data;
using UpFront.Supplier.Dispatcher.Model;

public class SupplierDispatcherService : ISupplierDispatcherService
{
    private readonly ISupplierDispatcherData _data;

    public SupplierDispatcherService(ISupplierDispatcherData data) => _data = data;

    public async Task<DispatchOrder> DispatchAsync(string supplierId, string orderId, CancellationToken ct = default)
    {
        var order = new DispatchOrder
        {
            Id = Guid.NewGuid(),
            SupplierId = supplierId,
            OrderId = orderId,
            Status = DispatchStatus.Dispatched,
            CreatedAt = DateTime.UtcNow,
            DispatchedAt = DateTime.UtcNow
        };
        return await _data.CreateAsync(order, ct);
    }

    public Task<DispatchOrder?> GetDispatchOrderAsync(Guid dispatchId, CancellationToken ct = default) =>
        _data.GetByIdAsync(dispatchId, ct);

    public Task<object?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
```

- [ ] **Step 6: Build solution to confirm no compile errors**

```powershell
dotnet build
```
Expected: `Build succeeded. 0 Error(s)`

- [ ] **Step 7: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Data/SupplierDispatcherDbContext.cs
git add UpFront.Supplier.Dispatcher.Data/ISupplierDispatcherData.cs
git add UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs
git add UpFront.Supplier.Dispatcher.Services/ISupplierDispatcherService.cs
git add UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs
git commit -m "feat: add SupplierConfiguration stubs to Data and Services layers"
```

---

### Task 3: TDD — Service.GetSupplierConfigurationAsync (null case)

**Files:**
- Modify: `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs`
- Modify: `UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs`

- [ ] **Step 1: Add `using System.Text.Json;` to the test file**

Add this line to the top of `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs` (after the existing usings):

```csharp
using System.Text.Json;
```

- [ ] **Step 2: Add the failing null test**

Append to the test class (before the closing `}`):

```csharp
    [Fact]
    public async Task GetSupplierConfigurationAsync_ReturnsNullWhenNotFound()
    {
        _data.GetSupplierConfigurationAsync("sup-1", Arg.Any<CancellationToken>())
             .Returns((SupplierConfiguration?)null);

        var result = await _sut.GetSupplierConfigurationAsync("sup-1");

        Assert.Null(result);
    }
```

- [ ] **Step 3: Run test — verify it fails**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests --filter "GetSupplierConfigurationAsync_ReturnsNullWhenNotFound"
```
Expected: FAIL — `NotImplementedException`

- [ ] **Step 4: Implement GetSupplierConfigurationAsync (null case only)**

Replace the stub in `SupplierDispatcherService.cs`:

```csharp
    public async Task<object?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default)
    {
        var config = await _data.GetSupplierConfigurationAsync(supplierId, ct);
        if (config is null) return null;

        return config.ConfigurationType switch
        {
            ConfigurationType.Sftp => (object?)JsonSerializer.Deserialize<SftpConfiguration>(config.ConfigurationData),
            ConfigurationType.Edi => (object?)JsonSerializer.Deserialize<EdiConfiguration>(config.ConfigurationData),
            _ => throw new InvalidOperationException($"Unknown configuration type: {config.ConfigurationType}")
        };
    }
```

- [ ] **Step 5: Run test — verify it passes**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests --filter "GetSupplierConfigurationAsync_ReturnsNullWhenNotFound"
```
Expected: PASS

- [ ] **Step 6: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs
git add UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs
git commit -m "feat: TDD GetSupplierConfigurationAsync null case"
```

---

### Task 4: TDD — Service.GetSupplierConfigurationAsync (SFTP + EDI deserialization)

**Files:**
- Modify: `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs`

- [ ] **Step 1: Add two failing tests**

Append to the test class:

```csharp
    [Fact]
    public async Task GetSupplierConfigurationAsync_ReturnsSftpConfigurationWhenTypeIsSftp()
    {
        var sftp = new SftpConfiguration { Host = "ftp.test.com", Port = 22, Username = "user", Password = "pass", RemotePath = "/out" };
        var config = new SupplierConfiguration
        {
            Id = Guid.NewGuid(),
            SupplierId = "sup-1",
            ConfigurationType = ConfigurationType.Sftp,
            ConfigurationData = JsonSerializer.Serialize(sftp)
        };
        _data.GetSupplierConfigurationAsync("sup-1", Arg.Any<CancellationToken>()).Returns(config);

        var result = await _sut.GetSupplierConfigurationAsync("sup-1");

        var typed = Assert.IsType<SftpConfiguration>(result);
        Assert.Equal("ftp.test.com", typed.Host);
        Assert.Equal(22, typed.Port);
    }

    [Fact]
    public async Task GetSupplierConfigurationAsync_ReturnsEdiConfigurationWhenTypeIsEdi()
    {
        var config = new SupplierConfiguration
        {
            Id = Guid.NewGuid(),
            SupplierId = "sup-1",
            ConfigurationType = ConfigurationType.Edi,
            ConfigurationData = JsonSerializer.Serialize(new EdiConfiguration())
        };
        _data.GetSupplierConfigurationAsync("sup-1", Arg.Any<CancellationToken>()).Returns(config);

        var result = await _sut.GetSupplierConfigurationAsync("sup-1");

        Assert.IsType<EdiConfiguration>(result);
    }
```

- [ ] **Step 2: Run tests — verify they fail**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests --filter "GetSupplierConfigurationAsync_ReturnsSftpConfiguration|GetSupplierConfigurationAsync_ReturnsEdiConfiguration"
```
Expected: FAIL — these tests should fail because the implementation already exists from Task 3... 

> **Note:** If these tests PASS immediately (the switch expression in Task 3 already covers SFTP/EDI), skip to Step 4 — the implementation from Task 3 already covers all cases. This is the correct TDD outcome.

- [ ] **Step 3: Run all GetSupplierConfiguration tests**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests --filter "GetSupplierConfigurationAsync"
```
Expected: all 3 PASS (implementation from Task 3 covers all branches)

- [ ] **Step 4: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs
git commit -m "feat: TDD GetSupplierConfigurationAsync Sftp and Edi deserialization"
```

---

### Task 5: TDD — Service.SaveSupplierConfigurationAsync

**Files:**
- Modify: `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs`
- Modify: `UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs`

- [ ] **Step 1: Add failing test**

Append to the test class:

```csharp
    [Fact]
    public async Task SaveSupplierConfigurationAsync_DelegatesToDataLayer()
    {
        var config = new SupplierConfiguration
        {
            Id = Guid.NewGuid(),
            SupplierId = "sup-1",
            ConfigurationType = ConfigurationType.Sftp,
            ConfigurationData = "{}"
        };
        _data.SaveSupplierConfigurationAsync(config, Arg.Any<CancellationToken>()).Returns(config);

        var result = await _sut.SaveSupplierConfigurationAsync(config);

        Assert.Equal(config.Id, result.Id);
        await _data.Received(1).SaveSupplierConfigurationAsync(config, Arg.Any<CancellationToken>());
    }
```

- [ ] **Step 2: Run test — verify it fails**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests --filter "SaveSupplierConfigurationAsync_DelegatesToDataLayer"
```
Expected: FAIL — `NotImplementedException`

- [ ] **Step 3: Implement SaveSupplierConfigurationAsync**

Replace the stub in `SupplierDispatcherService.cs`:

```csharp
    public Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default) =>
        _data.SaveSupplierConfigurationAsync(config, ct);
```

- [ ] **Step 4: Run all tests — verify all pass**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests
```
Expected: `Passed! - Failed: 0, Passed: 7, Skipped: 0`

- [ ] **Step 5: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs
git add UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs
git commit -m "feat: TDD SaveSupplierConfigurationAsync"
```

---

### Task 6: Implement SupplierDispatcherData methods

**Files:**
- Modify: `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs`

- [ ] **Step 1: Replace the two stubs with real implementations**

Replace the two `NotImplementedException` stubs added in Task 2 with:

```csharp
    public Task<SupplierConfiguration?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default) =>
        _db.SupplierConfigurations.FirstOrDefaultAsync(c => c.SupplierId == supplierId, ct);

    public async Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default)
    {
        var existing = await _db.SupplierConfigurations
            .FirstOrDefaultAsync(c => c.SupplierId == config.SupplierId, ct);

        if (existing is null)
        {
            config.Id = Guid.NewGuid();
            _db.SupplierConfigurations.Add(config);
        }
        else
        {
            existing.ConfigurationType = config.ConfigurationType;
            existing.ConfigurationData = config.ConfigurationData;
        }

        await _db.SaveChangesAsync(ct);
        return existing ?? config;
    }
```

- [ ] **Step 2: Build Data project**

```powershell
dotnet build UpFront.Supplier.Dispatcher.Data
```
Expected: `Build succeeded. 0 Error(s)`

- [ ] **Step 3: Run all tests**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests
```
Expected: `Passed! - Failed: 0, Passed: 7, Skipped: 0`

- [ ] **Step 4: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs
git commit -m "feat: implement SupplierDispatcherData.GetSupplierConfigurationAsync and SaveSupplierConfigurationAsync"
```

---

### Task 7: EF Core migration

**Files:**
- Create: migration files under `UpFront.Supplier.Dispatcher.Data/Migrations/`

- [ ] **Step 1: Ensure dotnet-ef global tool is installed**

```powershell
dotnet tool install --global dotnet-ef
```
Expected: tool installed, or `Tool 'dotnet-ef' is already installed.`

- [ ] **Step 2: Add migration**

```powershell
dotnet ef migrations add AddSupplierConfiguration --project UpFront.Supplier.Dispatcher.Data --startup-project UpFront.Supplier.Dispatcher.Grpc
```
Expected: `Build started... Done. ... To undo this action, use 'ef migrations remove'`

- [ ] **Step 3: Verify migration file was created**

```powershell
Get-ChildItem UpFront.Supplier.Dispatcher.Data/Migrations/
```
Expected: a file named `..._AddSupplierConfiguration.cs` is present.

- [ ] **Step 4: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Data/Migrations/
git commit -m "feat: add EF Core migration for SupplierConfigurations table"
```

---

### Task 8: Final verification

- [ ] **Step 1: Clean build**

```powershell
dotnet build --no-incremental
```
Expected: `Build succeeded. 0 Error(s)`

- [ ] **Step 2: Run full test suite**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests
```
Expected: `Passed! - Failed: 0, Passed: 7, Skipped: 0`

- [ ] **Step 3: Push to remote**

```powershell
git push
```
Expected: `master -> master`
