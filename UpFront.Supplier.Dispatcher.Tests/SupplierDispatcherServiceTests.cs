namespace UpFront.Supplier.Dispatcher.Tests;

using System.Text.Json;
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

    [Fact]
    public async Task GetDispatchOrderAsync_ReturnsOrderWhenFound()
    {
        var id = Guid.NewGuid();
        var expected = new DispatchOrder { Id = id, SupplierId = "s1", OrderId = "o1", Status = DispatchStatus.Dispatched };
        _data.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(expected);

        var result = await _sut.GetDispatchOrderAsync(id);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
    }

    [Fact]
    public async Task GetDispatchOrderAsync_ReturnsNullWhenNotFound()
    {
        var id = Guid.NewGuid();
        _data.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((DispatchOrder?)null);

        var result = await _sut.GetDispatchOrderAsync(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetSupplierConfigurationAsync_ReturnsNullWhenNotFound()
    {
        _data.GetSupplierConfigurationAsync("sup-1", Arg.Any<CancellationToken>())
             .Returns((SupplierConfiguration?)null);

        var result = await _sut.GetSupplierConfigurationAsync("sup-1");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetSupplierConfigurationAsync_ReturnsSftpConfigurationWhenTypeIsSftp()
    {
        var sftp = new SftpConfiguration { Host = "ftp.test.com", Port = 22, Username = "user", Password = "pass", RemotePath = "/out" };
        var config = new SupplierConfiguration
        {
            Id = Guid.NewGuid(),
            SupplierId = "sup-1",
            ConfigurationType = ConfigurationType.Sftp,
            ConfigurationData = JsonSerializer.Serialize(sftp)
        };
        _data.GetSupplierConfigurationAsync("sup-1", Arg.Any<CancellationToken>()).Returns(config);

        var result = await _sut.GetSupplierConfigurationAsync("sup-1");

        var typed = Assert.IsType<SftpConfiguration>(result);
        Assert.Equal("ftp.test.com", typed.Host);
        Assert.Equal(22, typed.Port);
    }

    [Fact]
    public async Task GetSupplierConfigurationAsync_ReturnsEdiConfigurationWhenTypeIsEdi()
    {
        var config = new SupplierConfiguration
        {
            Id = Guid.NewGuid(),
            SupplierId = "sup-1",
            ConfigurationType = ConfigurationType.Edi,
            ConfigurationData = JsonSerializer.Serialize(new EdiConfiguration())
        };
        _data.GetSupplierConfigurationAsync("sup-1", Arg.Any<CancellationToken>()).Returns(config);

        var result = await _sut.GetSupplierConfigurationAsync("sup-1");

        Assert.IsType<EdiConfiguration>(result);
    }

    [Fact]
    public async Task SaveSupplierConfigurationAsync_DelegatesToDataLayer()
    {
        var config = new SupplierConfiguration
        {
            Id = Guid.NewGuid(),
            SupplierId = "sup-1",
            ConfigurationType = ConfigurationType.Sftp,
            ConfigurationData = "{}"
        };
        _data.SaveSupplierConfigurationAsync(config, Arg.Any<CancellationToken>()).Returns(config);

        var result = await _sut.SaveSupplierConfigurationAsync(config);

        Assert.Equal(config.Id, result.Id);
        await _data.Received(1).SaveSupplierConfigurationAsync(config, Arg.Any<CancellationToken>());
    }
}
