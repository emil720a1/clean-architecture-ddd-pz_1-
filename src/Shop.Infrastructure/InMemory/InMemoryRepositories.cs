using System.Collections.Concurrent;
using Shop.Application.Abstractions;
using Shop.Domain.Catalog;
using Shop.Domain.Orders;

namespace Shop.Infrastructure.InMemory;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public Task AddAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        _orders[order.Id] = order;

        return Task.CompletedTask;
    }
    public Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _orders.Remove(id, out _);

        return Task.CompletedTask;
    }

    public Task<Order?> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _orders.TryGetValue(id, out var order);

        return Task.FromResult(order);
    }

    public Task SaveAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        _orders[order.Id] = order;

        return Task.CompletedTask;
    }
}

public sealed class InMemoryProductCatalog : IProductCatalog
{
    private readonly IReadOnlyCollection<Product> _products =
    [
        new Product(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Механічна клавіатура", 2499),
        new Product(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Бездротова миша", 1299),
        new Product(Guid.Parse("33333333-3333-3333-3333-333333333333"), "USB-C хаб", 899)
    ];

    public Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken = default) => Task.FromResult(_products);
    public Task<Product?> FindAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(_products.FirstOrDefault(product => product.Id == id));
}
