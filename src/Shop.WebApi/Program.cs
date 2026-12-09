using FluentValidation;
using Shop.Application.Abstractions;
using Shop.Application;
using Shop.Application.Orders;
using Shop.Infrastructure.InMemory;
using Shop.Infrastructure.Persistence.Postgres;
using Npgsql;
using Shop.Infrastructure.Caching;
using Shop.WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("Shop");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'Shop' is not configured.");
}

builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
builder.Services.AddScoped<IOrderRepository, PostgresOrderRepository>();

builder.Services.AddScoped<PostgresUnitOfWork>();

builder.Services.AddScoped<IUnitOfWork>(
    services => services.GetRequiredService<PostgresUnitOfWork>());

builder.Services.AddSingleton<PostgresDatabaseMigrator>();
builder.Services.AddSingleton<IProductCatalog, InMemoryProductCatalog>();
builder.Services.AddScoped<IDomainEventDispatcher, EventDispatcher>();
builder.Services.AddScoped<IHandleDomainEvent, OrderCreatedHandler>();
builder.Services.AddScoped<IProductRepository, PostgresProductRepository>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddEnyimMemcached(
    builder.Configuration.GetSection("enyimMemcached"),
    asDistributedCache: true);
builder.Services.AddScoped<IOrderCache, MemcachedOrderCache>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderCommandValidator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var migrator = scope.ServiceProvider.GetRequiredService<PostgresDatabaseMigrator>();
    await migrator.MigrateAsync();
}

if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

app.MapProductEndpoints();
app.MapOrderEndpoints();
app.Run();
