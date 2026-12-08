using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Shop.Application.Orders;

namespace Shop.WebApi.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(
            "/api/orders/{id:guid}",
            async (Guid id, OrderService service, CancellationToken ct) =>
            {
                var order = await service.GetAsync(id, ct);
                return order is null
                    ? Results.NotFound()
                    : Results.Ok(order);
            });

        endpoints.MapPost(
            "/api/orders",
            async (
                CreateOrderRequest request,
                OrderService service,
                CancellationToken ct) =>
            {
                var command = new CreateOrderCommand(
                    request.CustomerId,
                    request.Items
                        .Select(item => new CreateOrderItem(
                            item.ProductId,
                            item.Quantity))
                        .ToArray());

                try
                {
                    var orderId = await service.CreateAsync(command, ct);
                    return Results.Created(
                        $"/api/orders/{orderId}",
                        new CreateOrderResponseDto(orderId));
                }
                catch (Exception exception) when (
                    exception is ArgumentException
                    or InvalidOperationException
                    or KeyNotFoundException)
                {
                    return Results.BadRequest(new { error = exception.Message });
                }
            });

        endpoints.MapPost(
            "/api/orders/{id:guid}/confirm",
            async (
                Guid id,
                OrderService service,
                CancellationToken ct) =>
            {
                try
                {
                    await service.ConfirmAsync(id, ct);
                    return Results.NoContent();
                }
                catch (KeyNotFoundException exception)
                {
                    return Results.NotFound(new { error = exception.Message });
                }
                catch (InvalidOperationException exception)
                {
                    return Results.BadRequest(new { error = exception.Message });
                }
            });

        return endpoints;
    }
}

public sealed record CreateOrderRequest(
    Guid CustomerId,
    IReadOnlyCollection<CreateOrderItemRequest> Items);

public sealed record CreateOrderItemRequest(Guid ProductId, int Quantity);
