using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Abstractions;
using Shop.Domain.Orders;

namespace Shop.Application;

public sealed class EventDispatcher(IServiceProvider services)
    : IDomainEventDispatcher
{
    public async Task DispatchAsync(
        IReadOnlyCollection<IDomainEvent> events,
        CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in events)
        {
            var handlerType = typeof(IDomainEventHandler<>)
                .MakeGenericType(domainEvent.GetType());

            var handlers = services.GetServices(handlerType);

            foreach (var handler in handlers)
            {
                if (handler is not IHandleDomainEvent eventHandler)
                {
                    throw new InvalidOperationException(
                        $"Handler for {domainEvent.GetType().Name} has an invalid type.");
                }

                await eventHandler.HandleAsync(domainEvent, cancellationToken);
            }
        }
    }

}