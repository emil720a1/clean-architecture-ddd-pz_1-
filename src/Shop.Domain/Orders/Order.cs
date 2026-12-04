namespace Shop.Domain.Orders;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];
    private readonly List<IDomainEvent> _domainEvents = [];
    private Order() { }

    private Order(Guid customerId)
    {
        if (customerId == Guid.Empty) throw new ArgumentException("Customer id is required.", nameof(customerId));
        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Draft;
        _domainEvents.Add(new OrderCreated(Id, CustomerId, DateTimeOffset.UtcNow));
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public decimal Total => _items.Sum(item => item.Subtotal);

    public static Order Create(Guid customerId) => new(customerId);

    public static Order Reconstitute(
        Guid id,
        Guid customerId,
        OrderStatus status,
        IEnumerable<OrderItem> items)
    {
        if (id == Guid.Empty) throw new ArgumentException("Order id is required.", nameof(id));
        if (customerId == Guid.Empty) throw new ArgumentException("Customer id is required.", nameof(customerId));
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status));
        ArgumentNullException.ThrowIfNull(items);

        var order = new Order
        {
            Id = id,
            CustomerId = customerId,
            Status = status
        };

        order._items.AddRange(items);

        if (status == OrderStatus.Confirmed && order._items.Count == 0)
        {
            throw new InvalidOperationException("A confirmed order must contain at least one item.");
        }

        return order;
    }

    public void AddItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        EnsureDraft();
        var existing = _items.FirstOrDefault(item => item.ProductId == productId && item.UnitPrice == unitPrice);
        if (existing is not null)
        {
            _items.Remove(existing);
            _items.Add(new OrderItem(productId, productName, unitPrice, existing.Quantity + quantity));
            return;
        }

        _items.Add(new OrderItem(productId, productName, unitPrice, quantity));
    }

    public void Confirm()
    {
        EnsureDraft();
        if (_items.Count == 0) throw new InvalidOperationException("An order must contain at least one item.");
        Status = OrderStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Confirmed) throw new InvalidOperationException("A confirmed order cannot be cancelled here.");
        if (Status == OrderStatus.Cancelled) throw new InvalidOperationException("The order is already cancelled.");
        Status = OrderStatus.Cancelled;
    }

    private void EnsureDraft()
    {
        if (Status != OrderStatus.Draft) throw new InvalidOperationException("Only a draft order can be changed.");
    }
}
