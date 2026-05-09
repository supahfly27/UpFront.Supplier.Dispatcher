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
}
