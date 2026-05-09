namespace UpFront.Supplier.Dispatcher.Services;

using UpFront.Supplier.Dispatcher.Model;

public interface ISupplierDispatcherService
{
    Task<DispatchOrder> DispatchAsync(string supplierId, string orderId, CancellationToken ct = default);
    Task<DispatchOrder?> GetDispatchOrderAsync(Guid dispatchId, CancellationToken ct = default);
    Task<IDispatchConfiguration?> GetSupplierConfigurationAsync(string supplierId, CancellationToken ct = default);
    Task<SupplierConfiguration> SaveSupplierConfigurationAsync(SupplierConfiguration config, CancellationToken ct = default);
}
