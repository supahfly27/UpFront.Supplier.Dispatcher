namespace UpFront.Supplier.Dispatcher.Model;

public class SupplierConfiguration
{
    public Guid Id { get; set; }
    public string SupplierId { get; set; } = string.Empty;
    public ConfigurationType ConfigurationType { get; set; }
    public string ConfigurationData { get; set; } = string.Empty;
}

public enum ConfigurationType
{
    Sftp = 0,
    Edi = 1
}

public interface IDispatchConfiguration { }

public class SftpConfiguration : IDispatchConfiguration
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string RemotePath { get; set; } = string.Empty;
}

public class EdiConfiguration : IDispatchConfiguration { }
