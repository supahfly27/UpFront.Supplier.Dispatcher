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
