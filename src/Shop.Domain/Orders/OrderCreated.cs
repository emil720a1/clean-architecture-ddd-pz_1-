namespace Shop.Domain.Orders;

public sealed record OrderCreated(
    Guid OrderId,
    Guid CustomerId,
    DateTimeOffset OccurredAt) : IDomainEvent;
