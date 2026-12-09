using Shop.Application.Orders;

namespace Shop.Application.Abstractions;

public interface IOrderCache
{
    Task<OrderDto?> GetAsync(
        Guid orderId,
        CancellationToken cancellationToken);

    Task SetAsync(
        Guid orderId,
        OrderDto order,
        TimeSpan timeToLive,
        CancellationToken cancellationToken);

    Task RemoveAsync(
        Guid orderId,
        CancellationToken cancellationToken);
}