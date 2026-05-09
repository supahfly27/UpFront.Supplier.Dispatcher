namespace UpFront.Supplier.Dispatcher.Grpc.Services;

using global::Grpc.Core;
using UpFront.Supplier.Dispatcher.Services;

public class SupplierDispatcherGrpcService : SupplierDispatcher.SupplierDispatcherBase
{
    private readonly ISupplierDispatcherService _service;

    public SupplierDispatcherGrpcService(ISupplierDispatcherService service) => _service = service;

    public override async Task<DispatchReply> Dispatch(DispatchRequest request, ServerCallContext context)
    {
        var order = await _service.DispatchAsync(request.SupplierId, request.OrderId, context.CancellationToken);
        return new DispatchReply
        {
            DispatchId = order.Id.ToString(),
            Success = true,
            Message = "Dispatched successfully"
        };
    }

    public override async Task<DispatchOrderReply> GetDispatchOrder(GetDispatchOrderRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.DispatchId, out var id))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid dispatch ID format"));

        var order = await _service.GetDispatchOrderAsync(id, context.CancellationToken);
        if (order is null)
            throw new RpcException(new Status(StatusCode.NotFound, $"Dispatch order {request.DispatchId} not found"));

        return new DispatchOrderReply
        {
            DispatchId = order.Id.ToString(),
            SupplierId = order.SupplierId,
            OrderId = order.OrderId,
            Status = order.Status.ToString()
        };
    }
}
