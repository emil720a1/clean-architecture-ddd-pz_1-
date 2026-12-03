using Shop.Application.Abstractions;
using Shop.Application;
using Shop.Application.Orders;
using Shop.Infrastructure.InMemory;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<IProductCatalog, InMemoryProductCatalog>();
builder.Services.AddScoped<IDomainEventDispatcher, EventDispatcher>();
builder.Services.AddScoped<IDomainEventHandler<Shop.Domain.Orders.OrderCreated>, OrderCreatedHandler>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

app.MapGet("/api/products", async (IProductCatalog catalog, CancellationToken ct) => Results.Ok(await catalog.GetAllAsync(ct)));
app.MapGet("/api/orders/{id:guid}", async (Guid id, OrderService service, CancellationToken ct) =>
{
    var order = await service.GetAsync(id, ct);
    return order is null ? Results.NotFound() : Results.Ok(order);
});
app.MapPost("/api/orders", async (CreateOrderRequest request, OrderService service, CancellationToken ct) =>
{
    var command = new CreateOrderCommand(request.CustomerId, request.Items.Select(item => new CreateOrderItem(item.ProductId, item.Quantity)).ToArray());
    try { return Results.Created($"/api/orders/{await service.CreateAsync(command, ct)}", null); }
    catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or KeyNotFoundException)
    { return Results.BadRequest(new { error = exception.Message }); }
});
app.MapPost("/api/orders/{id:guid}/confirm", async (Guid id, OrderService service, CancellationToken ct) =>
{
    try { await service.ConfirmAsync(id, ct); return Results.NoContent(); }
    catch (KeyNotFoundException exception) { return Results.NotFound(new { error = exception.Message }); }
    catch (InvalidOperationException exception) { return Results.BadRequest(new { error = exception.Message }); }
});
app.Run();

public sealed record CreateOrderRequest(Guid CustomerId, IReadOnlyCollection<CreateOrderItemRequest> Items);
public sealed record CreateOrderItemRequest(Guid ProductId, int Quantity);
