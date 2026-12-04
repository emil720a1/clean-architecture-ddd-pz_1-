using Shop.Application.Abstractions;
using Shop.Domain.Orders;

namespace Shop.Application;

public sealed class EventDispatcher(
    IEnumerable<IHandleDomainEvent> handlers)
    : IDomainEventDispatcher
{
    public async Task DispatchAsync(
        IReadOnlyCollection<IDomainEvent> events,
        CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in events)
        {
            foreach (var handler in handlers.Where(
                         handler => handler.DomainEventType == domainEvent.GetType()))
            {
                await handler.HandleAsync(domainEvent, cancellationToken);
            }
        }
    }
}
