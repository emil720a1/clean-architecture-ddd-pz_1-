using Shop.Application.Abstractions;
using Shop.Domain.Orders;
using Microsoft.Extensions.Logging;

namespace Shop.Application.Orders;

public class OrderCreatedHandler(
    ILogger<OrderCreatedHandler> logger)
     : IDomainEventHandler<OrderCreated>
{
    public Task HandleAsync(
        OrderCreated domainEvent,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Order {OrderId} was created for customer {CustomerId}",
            domainEvent.OrderId,
            domainEvent.CustomerId);

        return Task.CompletedTask;
    }
}
