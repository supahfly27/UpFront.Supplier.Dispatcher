namespace UpFront.Supplier.Dispatcher.Data;

using Microsoft.EntityFrameworkCore;
using UpFront.Supplier.Dispatcher.Model;

public class SupplierDispatcherDbContext : DbContext
{
    public SupplierDispatcherDbContext(DbContextOptions<SupplierDispatcherDbContext> options) : base(options) { }

    public DbSet<DispatchOrder> DispatchOrders => Set<DispatchOrder>();
    public DbSet<SupplierConfiguration> SupplierConfigurations => Set<SupplierConfiguration>();
}
