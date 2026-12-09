using Shop.Application.Abstractions;
using Shop.Domain.Orders;

namespace Shop.Application.Orders;

public sealed record CreateOrderItem(Guid ProductId, int Quantity);
public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyCollection<CreateOrderItem> Items);

public sealed class OrderService(
    IOrderRepository orders,
    IProductCatalog catalog,
    IDomainEventDispatcher eventDispatcher,
    IUnitOfWork unitOfWork,
    IOrderCache orderCache)
{
    public async Task<Guid> CreateAsync(CreateOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = Order.Create(command.CustomerId);
        foreach (var requestedItem in command.Items)
        {
            var product = await catalog.FindAsync(requestedItem.ProductId, cancellationToken)
                ??
                throw new KeyNotFoundException($"Product {requestedItem.ProductId} was not found.");

            if (!product.IsAvailable)
                throw new InvalidOperationException($"Product '{product.Name}' is unavailable.");


            order.AddItem(product.Id, product.Name, product.Price, requestedItem.Quantity);
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await orders.AddAsync(order, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }

        await eventDispatcher.DispatchAsync(order.DomainEvents, cancellationToken);

        return order.Id;
    }

    public async Task<OrderDto?> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var cachedOrder = await orderCache.GetAsync(id, cancellationToken);

        if (cachedOrder is not null)
        {
            return cachedOrder;
        }

        var order = await orders.GetAsync(id, cancellationToken);

        if (order is null)
        {
            return null;
        }

        var orderDto = OrderDtoMapper.ToDto(order);

        await orderCache.SetAsync(
            id,
            orderDto,
            TimeSpan.FromSeconds(60),
            cancellationToken);

        return orderDto;
    }

    public async Task ConfirmAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await orders.GetAsync(id, cancellationToken)
                    ?? throw new KeyNotFoundException($"Order {id} was not found.");

        order.Confirm();

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await orders.SaveAsync(order, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }

        await orderCache.RemoveAsync(id, cancellationToken);
    }
}
