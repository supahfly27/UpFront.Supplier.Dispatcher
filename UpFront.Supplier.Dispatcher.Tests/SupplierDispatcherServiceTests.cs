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
