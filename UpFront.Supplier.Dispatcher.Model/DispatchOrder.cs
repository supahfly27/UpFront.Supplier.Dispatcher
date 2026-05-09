namespace UpFront.Supplier.Dispatcher.Model;

public class DispatchOrder
{
    public Guid Id { get; set; }
    public string SupplierId { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public DispatchStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DispatchedAt { get; set; }
}

public enum DispatchStatus
{
    Pending = 0,
    Dispatched = 1,
    Failed = 2
}
