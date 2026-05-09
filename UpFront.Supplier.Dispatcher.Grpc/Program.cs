var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGet("/", () => "UpFront Supplier Dispatcher gRPC service is running.");

app.Run();
