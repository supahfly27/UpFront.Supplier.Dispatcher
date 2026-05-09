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
