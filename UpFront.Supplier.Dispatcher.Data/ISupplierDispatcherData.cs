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
