# UpFront.Supplier.Dispatcher — Scaffold Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Scaffold a .NET 10 gRPC microservice solution (5 projects) with git, EF Core, xUnit v3, and a CLAUDE.md — mirroring the UpFront interface-driven layering pattern.

**Architecture:** Model → Data (EF Core + Npgsql) → Services → Grpc (ASP.NET Core gRPC host). Tests project targets Services + Data. Each layer exposes an interface consumed by the layer above; DI is wired in Grpc/Program.cs.

**Tech Stack:** .NET 10, EF Core 10, Npgsql 9.x, Grpc.AspNetCore 2.68, xUnit v3 (xunit.v3 1.0.0), NSubstitute 5.3.0.

**All commands run from:** `f:\git\UpFront\Dispatcher\UpFront.Supplier.Dispatcher\`

---

## File Map

| File | Purpose |
|------|---------|
| `.gitignore` | Standard .NET git ignore |
| `CLAUDE.md` | Architecture overview + commands |
| `UpFront.Supplier.Dispatcher.Model/DispatchOrder.cs` | Entity + DispatchStatus enum |
| `UpFront.Supplier.Dispatcher.Data/ISupplierDispatcherData.cs` | Data interface |
| `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherDbContext.cs` | EF Core DbContext |
| `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs` | EF Core repository implementation |
| `UpFront.Supplier.Dispatcher.Services/ISupplierDispatcherService.cs` | Service interface |
| `UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs` | Service implementation |
| `UpFront.Supplier.Dispatcher.Grpc/Protos/supplier_dispatcher.proto` | Protobuf contract |
| `UpFront.Supplier.Dispatcher.Grpc/Services/SupplierDispatcherGrpcService.cs` | gRPC handler |
| `UpFront.Supplier.Dispatcher.Grpc/Program.cs` | DI wiring + host setup |
| `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs` | xUnit v3 unit tests |

---

### Task 1: Initialize git repository

**Files:**
- Create: `.gitignore`

- [ ] **Step 1: Run git init**

```powershell
cd "f:\git\UpFront\Dispatcher\UpFront.Supplier.Dispatcher"
git init
```
Expected: `Initialized empty Git repository in .../UpFront.Supplier.Dispatcher/.git/`

- [ ] **Step 2: Generate .NET .gitignore**

```powershell
dotnet new gitignore
```
Expected: `.gitignore` file created.

- [ ] **Step 3: Commit**

```powershell
git add .gitignore
git commit -m "chore: init git with .NET gitignore"
```

---

### Task 2: Create Model, Data, Services class library projects

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Model/UpFront.Supplier.Dispatcher.Model.csproj`
- Create: `UpFront.Supplier.Dispatcher.Data/UpFront.Supplier.Dispatcher.Data.csproj`
- Create: `UpFront.Supplier.Dispatcher.Services/UpFront.Supplier.Dispatcher.Services.csproj`

- [ ] **Step 1: Scaffold three class libraries**

```powershell
dotnet new classlib -n UpFront.Supplier.Dispatcher.Model --framework net10.0
dotnet new classlib -n UpFront.Supplier.Dispatcher.Data --framework net10.0
dotnet new classlib -n UpFront.Supplier.Dispatcher.Services --framework net10.0
```

- [ ] **Step 2: Remove default Class1.cs files**

```powershell
Remove-Item UpFront.Supplier.Dispatcher.Model/Class1.cs
Remove-Item UpFront.Supplier.Dispatcher.Data/Class1.cs
Remove-Item UpFront.Supplier.Dispatcher.Services/Class1.cs
```

- [ ] **Step 3: Add projects to solution**

```powershell
dotnet sln UpFront.Supplier.Dispatcher.slnx add UpFront.Supplier.Dispatcher.Model/UpFront.Supplier.Dispatcher.Model.csproj
dotnet sln UpFront.Supplier.Dispatcher.slnx add UpFront.Supplier.Dispatcher.Data/UpFront.Supplier.Dispatcher.Data.csproj
dotnet sln UpFront.Supplier.Dispatcher.slnx add UpFront.Supplier.Dispatcher.Services/UpFront.Supplier.Dispatcher.Services.csproj
```

- [ ] **Step 4: Commit**

```powershell
git add .
git commit -m "chore: scaffold Model, Data, Services class libraries"
```

---

### Task 3: Create Tests and Grpc projects

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Tests/UpFront.Supplier.Dispatcher.Tests.csproj`
- Create: `UpFront.Supplier.Dispatcher.Grpc/UpFront.Supplier.Dispatcher.Grpc.csproj`

- [ ] **Step 1: Create test project**

```powershell
dotnet new xunit -n UpFront.Supplier.Dispatcher.Tests --framework net10.0
```

- [ ] **Step 2: Upgrade test project to xUnit v3 — replace Tests csproj content**

Overwrite `UpFront.Supplier.Dispatcher.Tests/UpFront.Supplier.Dispatcher.Tests.csproj` with:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <IsPackable>false</IsPackable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" />
    <PackageReference Include="xunit.v3" Version="1.0.0" />
    <PackageReference Include="xunit.runner.visualstudio" Version="3.0.0" />
    <PackageReference Include="NSubstitute" Version="5.3.0" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\UpFront.Supplier.Dispatcher.Services\UpFront.Supplier.Dispatcher.Services.csproj" />
    <ProjectReference Include="..\UpFront.Supplier.Dispatcher.Data\UpFront.Supplier.Dispatcher.Data.csproj" />
    <ProjectReference Include="..\UpFront.Supplier.Dispatcher.Model\UpFront.Supplier.Dispatcher.Model.csproj" />
  </ItemGroup>
</Project>
```

- [ ] **Step 3: Delete auto-generated test file**

```powershell
Remove-Item UpFront.Supplier.Dispatcher.Tests/UnitTest1.cs
```

- [ ] **Step 4: Create gRPC project**

```powershell
dotnet new grpc -n UpFront.Supplier.Dispatcher.Grpc --framework net10.0
```

- [ ] **Step 5: Delete gRPC template files**

```powershell
Remove-Item UpFront.Supplier.Dispatcher.Grpc/Protos/greet.proto
Remove-Item UpFront.Supplier.Dispatcher.Grpc/Services/GreeterService.cs
```

- [ ] **Step 6: Add projects to solution**

```powershell
dotnet sln UpFront.Supplier.Dispatcher.slnx add UpFront.Supplier.Dispatcher.Tests/UpFront.Supplier.Dispatcher.Tests.csproj
dotnet sln UpFront.Supplier.Dispatcher.slnx add UpFront.Supplier.Dispatcher.Grpc/UpFront.Supplier.Dispatcher.Grpc.csproj
```

- [ ] **Step 7: Commit**

```powershell
git add .
git commit -m "chore: scaffold Tests (xUnit v3) and Grpc projects"
```

---

### Task 4: Configure project references and EF Core packages

**Files:**
- Modify: `UpFront.Supplier.Dispatcher.Data/UpFront.Supplier.Dispatcher.Data.csproj`
- Modify: `UpFront.Supplier.Dispatcher.Services/UpFront.Supplier.Dispatcher.Services.csproj`
- Modify: `UpFront.Supplier.Dispatcher.Grpc/UpFront.Supplier.Dispatcher.Grpc.csproj`

- [ ] **Step 1: Add EF Core + Npgsql packages to Data**

```powershell
dotnet add UpFront.Supplier.Dispatcher.Data package Microsoft.EntityFrameworkCore --version 10.0.0
dotnet add UpFront.Supplier.Dispatcher.Data package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.4
dotnet add UpFront.Supplier.Dispatcher.Data package Microsoft.EntityFrameworkCore.Design --version 10.0.0
```

- [ ] **Step 2: Add Model reference to Data**

```powershell
dotnet add UpFront.Supplier.Dispatcher.Data reference UpFront.Supplier.Dispatcher.Model/UpFront.Supplier.Dispatcher.Model.csproj
```

- [ ] **Step 3: Add Data + Model references to Services**

```powershell
dotnet add UpFront.Supplier.Dispatcher.Services reference UpFront.Supplier.Dispatcher.Data/UpFront.Supplier.Dispatcher.Data.csproj
dotnet add UpFront.Supplier.Dispatcher.Services reference UpFront.Supplier.Dispatcher.Model/UpFront.Supplier.Dispatcher.Model.csproj
```

- [ ] **Step 4: Add Services + Model references to Grpc, plus Npgsql for DI**

```powershell
dotnet add UpFront.Supplier.Dispatcher.Grpc reference UpFront.Supplier.Dispatcher.Services/UpFront.Supplier.Dispatcher.Services.csproj
dotnet add UpFront.Supplier.Dispatcher.Grpc reference UpFront.Supplier.Dispatcher.Data/UpFront.Supplier.Dispatcher.Data.csproj
dotnet add UpFront.Supplier.Dispatcher.Grpc reference UpFront.Supplier.Dispatcher.Model/UpFront.Supplier.Dispatcher.Model.csproj
dotnet add UpFront.Supplier.Dispatcher.Grpc package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.4
```

- [ ] **Step 5: Restore and verify it compiles**

```powershell
dotnet restore
dotnet build
```
Expected: `Build succeeded. 0 Error(s)`

- [ ] **Step 6: Commit**

```powershell
git add .
git commit -m "chore: wire project references and add EF Core + Npgsql packages"
```

---

### Task 5: Implement Model — DispatchOrder entity

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Model/DispatchOrder.cs`

- [ ] **Step 1: Create DispatchOrder.cs**

```csharp
// UpFront.Supplier.Dispatcher.Model/DispatchOrder.cs
namespace UpFront.Supplier.Dispatcher.Model;

public class DispatchOrder
{
    public Guid Id { get; set; }
    public string SupplierId { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public DispatchStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DispatchedAt { get; set; }
}

public enum DispatchStatus
{
    Pending = 0,
    Dispatched = 1,
    Failed = 2
}
```

- [ ] **Step 2: Build to confirm no errors**

```powershell
dotnet build UpFront.Supplier.Dispatcher.Model
```
Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Model/DispatchOrder.cs
git commit -m "feat: add DispatchOrder entity and DispatchStatus enum"
```

---

### Task 6: Implement Data layer — IData interface + DbContext

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Data/ISupplierDispatcherData.cs`
- Create: `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherDbContext.cs`

- [ ] **Step 1: Create ISupplierDispatcherData.cs**

```csharp
// UpFront.Supplier.Dispatcher.Data/ISupplierDispatcherData.cs
namespace UpFront.Supplier.Dispatcher.Data;

using UpFront.Supplier.Dispatcher.Model;

public interface ISupplierDispatcherData
{
    Task<DispatchOrder> CreateAsync(DispatchOrder order, CancellationToken ct = default);
    Task<DispatchOrder?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<DispatchOrder> UpdateAsync(DispatchOrder order, CancellationToken ct = default);
}
```

- [ ] **Step 2: Create SupplierDispatcherDbContext.cs**

```csharp
// UpFront.Supplier.Dispatcher.Data/SupplierDispatcherDbContext.cs
namespace UpFront.Supplier.Dispatcher.Data;

using Microsoft.EntityFrameworkCore;
using UpFront.Supplier.Dispatcher.Model;

public class SupplierDispatcherDbContext : DbContext
{
    public SupplierDispatcherDbContext(DbContextOptions<SupplierDispatcherDbContext> options) : base(options) { }

    public DbSet<DispatchOrder> DispatchOrders => Set<DispatchOrder>();
}
```

- [ ] **Step 3: Build to confirm no errors**

```powershell
dotnet build UpFront.Supplier.Dispatcher.Data
```
Expected: `Build succeeded.`

- [ ] **Step 4: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Data/ISupplierDispatcherData.cs
git add UpFront.Supplier.Dispatcher.Data/SupplierDispatcherDbContext.cs
git commit -m "feat: add ISupplierDispatcherData interface and DbContext"
```

---

### Task 7: TDD — SupplierDispatcherService.DispatchAsync

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Services/ISupplierDispatcherService.cs`
- Create: `UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs`
- Create: `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs`

- [ ] **Step 1: Create ISupplierDispatcherService.cs**

```csharp
// UpFront.Supplier.Dispatcher.Services/ISupplierDispatcherService.cs
namespace UpFront.Supplier.Dispatcher.Services;

using UpFront.Supplier.Dispatcher.Model;

public interface ISupplierDispatcherService
{
    Task<DispatchOrder> DispatchAsync(string supplierId, string orderId, CancellationToken ct = default);
    Task<DispatchOrder?> GetDispatchOrderAsync(Guid dispatchId, CancellationToken ct = default);
}
```

- [ ] **Step 2: Create stub SupplierDispatcherService.cs (throws — so test fails)**

```csharp
// UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs
namespace UpFront.Supplier.Dispatcher.Services;

using UpFront.Supplier.Dispatcher.Data;
using UpFront.Supplier.Dispatcher.Model;

public class SupplierDispatcherService : ISupplierDispatcherService
{
    private readonly ISupplierDispatcherData _data;

    public SupplierDispatcherService(ISupplierDispatcherData data) => _data = data;

    public Task<DispatchOrder> DispatchAsync(string supplierId, string orderId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<DispatchOrder?> GetDispatchOrderAsync(Guid dispatchId, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
```

- [ ] **Step 3: Write the failing test**

Create `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs`:

```csharp
namespace UpFront.Supplier.Dispatcher.Tests;

using NSubstitute;
using UpFront.Supplier.Dispatcher.Data;
using UpFront.Supplier.Dispatcher.Model;
using UpFront.Supplier.Dispatcher.Services;

public class SupplierDispatcherServiceTests
{
    private readonly ISupplierDispatcherData _data = Substitute.For<ISupplierDispatcherData>();
    private readonly SupplierDispatcherService _sut;

    public SupplierDispatcherServiceTests() => _sut = new SupplierDispatcherService(_data);

    [Fact]
    public async Task DispatchAsync_CreatesOrderWithDispatchedStatus()
    {
        _data.CreateAsync(Arg.Any<DispatchOrder>(), Arg.Any<CancellationToken>())
             .Returns(ci => ci.Arg<DispatchOrder>());

        var result = await _sut.DispatchAsync("supplier-1", "order-1");

        Assert.Equal(DispatchStatus.Dispatched, result.Status);
        Assert.Equal("supplier-1", result.SupplierId);
        Assert.Equal("order-1", result.OrderId);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.NotNull(result.DispatchedAt);
    }
}
```

- [ ] **Step 4: Run test — verify it fails**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests --filter "DispatchAsync_CreatesOrderWithDispatchedStatus" -v normal
```
Expected: FAIL — `NotImplementedException`

- [ ] **Step 5: Implement DispatchAsync**

Replace the `DispatchAsync` stub in `SupplierDispatcherService.cs`:

```csharp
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
```

- [ ] **Step 6: Run test — verify it passes**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests --filter "DispatchAsync_CreatesOrderWithDispatchedStatus" -v normal
```
Expected: PASS

- [ ] **Step 7: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Services/ISupplierDispatcherService.cs
git add UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs
git add UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs
git commit -m "feat: TDD SupplierDispatcherService.DispatchAsync"
```

---

### Task 8: TDD — SupplierDispatcherService.GetDispatchOrderAsync

**Files:**
- Modify: `UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs`
- Modify: `UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs`

- [ ] **Step 1: Add failing tests for GetDispatchOrderAsync**

Append two `[Fact]` methods to `SupplierDispatcherServiceTests`:

```csharp
[Fact]
public async Task GetDispatchOrderAsync_ReturnsOrderWhenFound()
{
    var id = Guid.NewGuid();
    var expected = new DispatchOrder { Id = id, SupplierId = "s1", OrderId = "o1", Status = DispatchStatus.Dispatched };
    _data.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(expected);

    var result = await _sut.GetDispatchOrderAsync(id);

    Assert.NotNull(result);
    Assert.Equal(id, result.Id);
}

[Fact]
public async Task GetDispatchOrderAsync_ReturnsNullWhenNotFound()
{
    var id = Guid.NewGuid();
    _data.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((DispatchOrder?)null);

    var result = await _sut.GetDispatchOrderAsync(id);

    Assert.Null(result);
}
```

- [ ] **Step 2: Run tests — verify they fail**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests --filter "GetDispatchOrderAsync" -v normal
```
Expected: FAIL — `NotImplementedException`

- [ ] **Step 3: Implement GetDispatchOrderAsync**

Replace the stub in `SupplierDispatcherService.cs`:

```csharp
public Task<DispatchOrder?> GetDispatchOrderAsync(Guid dispatchId, CancellationToken ct = default) =>
    _data.GetByIdAsync(dispatchId, ct);
```

- [ ] **Step 4: Run all tests — verify they pass**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests -v normal
```
Expected: all 3 tests PASS

- [ ] **Step 5: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Services/SupplierDispatcherService.cs
git add UpFront.Supplier.Dispatcher.Tests/SupplierDispatcherServiceTests.cs
git commit -m "feat: TDD SupplierDispatcherService.GetDispatchOrderAsync"
```

---

### Task 9: Implement SupplierDispatcherData (EF Core repository)

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs`

- [ ] **Step 1: Create SupplierDispatcherData.cs**

```csharp
// UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs
namespace UpFront.Supplier.Dispatcher.Data;

using Microsoft.EntityFrameworkCore;
using UpFront.Supplier.Dispatcher.Model;

public class SupplierDispatcherData : ISupplierDispatcherData
{
    private readonly SupplierDispatcherDbContext _db;

    public SupplierDispatcherData(SupplierDispatcherDbContext db) => _db = db;

    public async Task<DispatchOrder> CreateAsync(DispatchOrder order, CancellationToken ct = default)
    {
        _db.DispatchOrders.Add(order);
        await _db.SaveChangesAsync(ct);
        return order;
    }

    public Task<DispatchOrder?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.DispatchOrders.FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<DispatchOrder> UpdateAsync(DispatchOrder order, CancellationToken ct = default)
    {
        _db.DispatchOrders.Update(order);
        await _db.SaveChangesAsync(ct);
        return order;
    }
}
```

- [ ] **Step 2: Build Data project**

```powershell
dotnet build UpFront.Supplier.Dispatcher.Data
```
Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Data/SupplierDispatcherData.cs
git commit -m "feat: implement SupplierDispatcherData EF Core repository"
```

---

### Task 10: Add gRPC proto contract

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Grpc/Protos/supplier_dispatcher.proto`
- Modify: `UpFront.Supplier.Dispatcher.Grpc/UpFront.Supplier.Dispatcher.Grpc.csproj`

- [ ] **Step 1: Create the proto file**

```protobuf
// UpFront.Supplier.Dispatcher.Grpc/Protos/supplier_dispatcher.proto
syntax = "proto3";

option csharp_namespace = "UpFront.Supplier.Dispatcher.Grpc";

package supplier_dispatcher;

service SupplierDispatcher {
  rpc Dispatch (DispatchRequest) returns (DispatchReply);
  rpc GetDispatchOrder (GetDispatchOrderRequest) returns (DispatchOrderReply);
}

message DispatchRequest {
  string supplier_id = 1;
  string order_id = 2;
}

message DispatchReply {
  string dispatch_id = 1;
  bool success = 2;
  string message = 3;
}

message GetDispatchOrderRequest {
  string dispatch_id = 1;
}

message DispatchOrderReply {
  string dispatch_id = 1;
  string supplier_id = 2;
  string order_id = 3;
  string status = 4;
}
```

- [ ] **Step 2: Register proto in Grpc.csproj**

In `UpFront.Supplier.Dispatcher.Grpc/UpFront.Supplier.Dispatcher.Grpc.csproj`, add inside `<Project>`:

```xml
  <ItemGroup>
    <Protobuf Include="Protos\supplier_dispatcher.proto" GrpcServices="Server" />
  </ItemGroup>
```

Remove the existing `<Protobuf Include="Protos\greet.proto" .../>` entry if `dotnet new grpc` left one.

- [ ] **Step 3: Build to generate gRPC stubs**

```powershell
dotnet build UpFront.Supplier.Dispatcher.Grpc
```
Expected: `Build succeeded.` (this generates `SupplierDispatcher.SupplierDispatcherBase` and message types)

- [ ] **Step 4: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Grpc/Protos/supplier_dispatcher.proto
git add UpFront.Supplier.Dispatcher.Grpc/UpFront.Supplier.Dispatcher.Grpc.csproj
git commit -m "feat: add supplier_dispatcher.proto gRPC contract"
```

---

### Task 11: Implement gRPC service handler

**Files:**
- Create: `UpFront.Supplier.Dispatcher.Grpc/Services/SupplierDispatcherGrpcService.cs`

- [ ] **Step 1: Create SupplierDispatcherGrpcService.cs**

```csharp
// UpFront.Supplier.Dispatcher.Grpc/Services/SupplierDispatcherGrpcService.cs
namespace UpFront.Supplier.Dispatcher.Grpc.Services;

using global::Grpc.Core;
using UpFront.Supplier.Dispatcher.Services;

public class SupplierDispatcherGrpcService : SupplierDispatcher.SupplierDispatcherBase
{
    private readonly ISupplierDispatcherService _service;

    public SupplierDispatcherGrpcService(ISupplierDispatcherService service) => _service = service;

    public override async Task<DispatchReply> Dispatch(DispatchRequest request, ServerCallContext context)
    {
        var order = await _service.DispatchAsync(request.SupplierId, request.OrderId, context.CancellationToken);
        return new DispatchReply
        {
            DispatchId = order.Id.ToString(),
            Success = true,
            Message = "Dispatched successfully"
        };
    }

    public override async Task<DispatchOrderReply> GetDispatchOrder(GetDispatchOrderRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.DispatchId, out var id))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid dispatch ID format"));

        var order = await _service.GetDispatchOrderAsync(id, context.CancellationToken);
        if (order is null)
            throw new RpcException(new Status(StatusCode.NotFound, $"Dispatch order {request.DispatchId} not found"));

        return new DispatchOrderReply
        {
            DispatchId = order.Id.ToString(),
            SupplierId = order.SupplierId,
            OrderId = order.OrderId,
            Status = order.Status.ToString()
        };
    }
}
```

- [ ] **Step 2: Build to confirm no errors**

```powershell
dotnet build UpFront.Supplier.Dispatcher.Grpc
```
Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Grpc/Services/SupplierDispatcherGrpcService.cs
git commit -m "feat: implement SupplierDispatcherGrpcService handler"
```

---

### Task 12: Wire DI in Program.cs

**Files:**
- Modify: `UpFront.Supplier.Dispatcher.Grpc/Program.cs`

- [ ] **Step 1: Replace Program.cs content**

```csharp
// UpFront.Supplier.Dispatcher.Grpc/Program.cs
using Microsoft.EntityFrameworkCore;
using UpFront.Supplier.Dispatcher.Data;
using UpFront.Supplier.Dispatcher.Grpc.Services;
using UpFront.Supplier.Dispatcher.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var connectionString =
    Environment.GetEnvironmentVariable("UPFRONT_DISPATCHER_DB_CONNECTION")
    ?? "Host=localhost;Port=5432;Database=UpFrontSupplierDispatcherDB;Username=sa;Password=ChangeMe@123";

builder.Services.AddDbContext<SupplierDispatcherDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ISupplierDispatcherData, SupplierDispatcherData>();
builder.Services.AddScoped<ISupplierDispatcherService, SupplierDispatcherService>();

var app = builder.Build();

app.MapGrpcService<SupplierDispatcherGrpcService>();
app.MapGet("/", () => "UpFront Supplier Dispatcher gRPC service is running.");

app.Run();
```

- [ ] **Step 2: Full solution build**

```powershell
dotnet build
```
Expected: `Build succeeded. 0 Error(s)`

- [ ] **Step 3: Run all tests**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests -v normal
```
Expected: 3 tests pass.

- [ ] **Step 4: Commit**

```powershell
git add UpFront.Supplier.Dispatcher.Grpc/Program.cs
git commit -m "feat: wire DI in Grpc/Program.cs"
```

---

### Task 13: Create CLAUDE.md

**Files:**
- Create: `CLAUDE.md`

- [ ] **Step 1: Create CLAUDE.md at solution root**

```markdown
# CLAUDE.md — UpFront.Supplier.Dispatcher

## What Is This?

gRPC microservice for dispatching supplier orders in the UpFront platform.

## System Map

```
UpFront.Supplier.Dispatcher.Model    (no dependencies)
    ↑
UpFront.Supplier.Dispatcher.Data     (→ Model; EF Core 10 + Npgsql)
    ↑
UpFront.Supplier.Dispatcher.Services (→ Data, Model)
    ↑
UpFront.Supplier.Dispatcher.Grpc     (→ Services, Model; gRPC ASP.NET Core host)

UpFront.Supplier.Dispatcher.Tests    (→ Services, Data, Model; xUnit v3 + NSubstitute)
```

## Commands

```bash
# Run from solution root
dotnet build
dotnet test UpFront.Supplier.Dispatcher.Tests
dotnet run --project UpFront.Supplier.Dispatcher.Grpc

# Migrations
dotnet ef migrations add <Name> --project UpFront.Supplier.Dispatcher.Data --startup-project UpFront.Supplier.Dispatcher.Grpc
dotnet ef database update --project UpFront.Supplier.Dispatcher.Data --startup-project UpFront.Supplier.Dispatcher.Grpc
```

## Local DB Default

`Host=localhost;Port=5432;Database=UpFrontSupplierDispatcherDB;Username=sa;Password=ChangeMe@123`

Override via `UPFRONT_DISPATCHER_DB_CONNECTION` env var.

## Task → Read These First

| Task | Read These |
|------|-----------|
| Add entity | `Model/` → add entity, DbSet in DbContext, add migration |
| Add data access | `Data/ISupplierDispatcherData.cs` + `SupplierDispatcherData.cs` |
| Add business logic | `Services/ISupplierDispatcherService.cs` + `SupplierDispatcherService.cs` |
| Add gRPC endpoint | `Grpc/Protos/supplier_dispatcher.proto` + `Grpc/Services/SupplierDispatcherGrpcService.cs` |
```

- [ ] **Step 2: Commit**

```powershell
git add CLAUDE.md
git commit -m "docs: add CLAUDE.md with architecture overview and commands"
```

---

### Task 14: Final verification

- [ ] **Step 1: Clean build**

```powershell
dotnet build --no-incremental
```
Expected: `Build succeeded. 0 Error(s) 0 Warning(s)` (warnings about nullable reference types are acceptable)

- [ ] **Step 2: Run full test suite**

```powershell
dotnet test UpFront.Supplier.Dispatcher.Tests -v normal
```
Expected:
```
Test summary: total: 3, failed: 0, succeeded: 3, skipped: 0
```

- [ ] **Step 3: Verify gRPC project starts (Ctrl+C to stop)**

```powershell
dotnet run --project UpFront.Supplier.Dispatcher.Grpc
```
Expected output includes: `Now listening on: http://localhost:5296` (port may differ)
Stop with `Ctrl+C`.

- [ ] **Step 4: Commit all remaining files if any unstaged**

```powershell
git status
git add .
git commit -m "chore: final scaffold verification"
```
