using Shop.Domain.Orders;

namespace Shop.Application.Abstractions;

public interface IHandleDomainEvent
{
    Type DomainEventType { get; }

    Task HandleAsync(
        IDomainEvent domainEvent,
        CancellationToken cancellationToken = default);
}

public interface IDomainEventHandler<TDomainEvent>
    : IHandleDomainEvent
    where TDomainEvent : IDomainEvent
{
    Type IHandleDomainEvent.DomainEventType => typeof(TDomainEvent);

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
