namespace Shop.Domain.Orders;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
