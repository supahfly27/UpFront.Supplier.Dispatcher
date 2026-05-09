# UpFront.Supplier.Dispatcher — Architecture Design

**Date:** 2026-05-09  
**Status:** Approved

## Overview

A gRPC-based microservice that dispatches supplier orders for the UpFront platform. Follows the same interface-driven layered architecture as the main UpFront codebase.

## Project Structure

```
UpFront.Supplier.Dispatcher/
├── UpFront.Supplier.Dispatcher.slnx         # existing solution file
├── UpFront.Supplier.Dispatcher.Model/       # entities, DTOs, no dependencies
├── UpFront.Supplier.Dispatcher.Data/        # EF Core, IData interfaces + implementations
├── UpFront.Supplier.Dispatcher.Services/    # IService interfaces + implementations
├── UpFront.Supplier.Dispatcher.Grpc/        # gRPC Worker Service host (entry point)
├── UpFront.Supplier.Dispatcher.Tests/       # xUnit v3 unit tests
├── docs/
│   └── superpowers/specs/
└── CLAUDE.md
```

## Dependency Graph

```
Model  (no dependencies)
  ↑
Data   (→ Model; EF Core 10 + Npgsql)
  ↑
Services (→ Data, Model; IService + IData interfaces)
  ↑
Grpc   (→ Services, Model; gRPC Worker Service host)

Tests  (→ Services, Data, Model)
```

## Projects

### UpFront.Supplier.Dispatcher.Model
- **Type:** .NET 10 class library
- **Purpose:** Entity classes, value objects, shared DTOs
- **Conventions:** Plain C# classes, no framework dependencies

### UpFront.Supplier.Dispatcher.Data
- **Type:** .NET 10 class library
- **Purpose:** EF Core DbContext, repository implementations, `IData` interfaces
- **Dependencies:** EF Core 10, Npgsql provider, Model project
- **Conventions:** `ISupplierDispatcherData` interface + `SupplierDispatcherData` implementation; `SupplierDispatcherDbContext`

### UpFront.Supplier.Dispatcher.Services
- **Type:** .NET 10 class library
- **Purpose:** Business logic, `IService` interfaces and implementations
- **Dependencies:** Data project, Model project
- **Conventions:** `ISupplierDispatcherService` interface + `SupplierDispatcherService` implementation

### UpFront.Supplier.Dispatcher.Grpc
- **Type:** .NET 10 gRPC Worker Service
- **Purpose:** gRPC host — exposes service operations via Protobuf contracts
- **Dependencies:** Services project, Model project
- **Conventions:** `.proto` files in `Protos/`; generated stubs via `Grpc.Tools`; `Program.cs` wires DI

### UpFront.Supplier.Dispatcher.Tests
- **Type:** .NET 10 xUnit v3 test project
- **Purpose:** Unit tests for Services and Data layers
- **Dependencies:** Services, Data, Model projects
- **Frameworks:** xUnit v3, NSubstitute

## Architecture Pattern

Interface-driven layering (mirrors main UpFront repo):
- Each layer exposes an interface consumed by the layer above
- Implementations are registered in DI in `Grpc/Program.cs`
- Tests mock interfaces to isolate units under test

## Git Repository

Initialized at solution root (`UpFront.Supplier.Dispatcher/`). Independent from the parent UpFront monorepo.

## Commands

```bash
# Run from solution root
dotnet build
dotnet test UpFront.Supplier.Dispatcher.Tests

# Run gRPC service
dotnet run --project UpFront.Supplier.Dispatcher.Grpc

# Migrations (once entities are added)
dotnet ef migrations add <Name> --project UpFront.Supplier.Dispatcher.Data --startup-project UpFront.Supplier.Dispatcher.Grpc
dotnet ef database update --project UpFront.Supplier.Dispatcher.Data --startup-project UpFront.Supplier.Dispatcher.Grpc
```

## Local DB Default

| DB | Connection String |
|---|---|
| Dispatcher | `Host=localhost;Port=5432;Database=UpFrontSupplierDispatcherDB;Username=sa;Password=ChangeMe@123` |

Override via `UPFRONT_DISPATCHER_DB_CONNECTION` env var.
