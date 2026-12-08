using Shop.Domain.Orders;

namespace Shop.Application.Orders;

public sealed record OrderItemDto(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal);

public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    IReadOnlyCollection<OrderItemDto> Items,
    decimal Total);

public sealed record CreateOrderResponseDto(Guid Id);

public static class OrderDtoMapper
{
    public static OrderDto ToDto(Order order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.Items
            .Select(item => new OrderItemDto(
                item.ProductId,
                item.ProductName,
                item.UnitPrice,
                item.Quantity,
                item.Subtotal))
            .ToArray(),
        order.Total);
}
