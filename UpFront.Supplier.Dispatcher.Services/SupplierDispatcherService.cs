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
