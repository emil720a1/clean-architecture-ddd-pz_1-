using Shop.Domain.Orders;

namespace Shop.Application.Abstractions;

public interface IHandleDomainEvent
{
    Task HandleAsync(
        IDomainEvent domainEvent,
        CancellationToken cancellationToken = default);
}

public interface IDomainEventHandler<TDomainEvent>
    : IHandleDomainEvent
    where TDomainEvent : IDomainEvent
{
    Task HandleAsync(
        TDomainEvent domainEvent,
        CancellationToken cancellationToken = default);

    async Task IHandleDomainEvent.HandleAsync(
        IDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        await HandleAsync((TDomainEvent)domainEvent, cancellationToken);
    }
}
