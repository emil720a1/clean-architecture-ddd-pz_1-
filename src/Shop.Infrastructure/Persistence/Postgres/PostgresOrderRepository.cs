using Dapper;
using Npgsql;
using Shop.Application.Abstractions;
using Shop.Domain.Orders;

namespace Shop.Infrastructure.Persistence.Postgres;

public sealed class PostgresOrderRepository(
    NpgsqlDataSource dataSource,
    PostgresUnitOfWork unitOfWork) : IOrderRepository
{
    public async Task AddAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        var connection = unitOfWork.Connection;
        var transaction = unitOfWork.Transaction;

        const string insertOrderSql = """
            INSERT INTO orders (id, customer_id, status)
            VALUES (@Id, @CustomerId, @Status);
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(
                insertOrderSql,
                new
                {
                    order.Id,
                    order.CustomerId,
                    Status = order.Status.ToString()
                },
                transaction: transaction,
                cancellationToken: cancellationToken));

        const string insertOrderItemsSql = """
            INSERT INTO order_items
                (order_id, line_number, product_id, product_name, unit_price, quantity)
            VALUES
                (@OrderId, @LineNumber, @ProductId, @ProductName, @UnitPrice, @Quantity);
            """;

        var orderItems = order.Items.Select((item, index) => new
        {
            OrderId = order.Id,
            LineNumber = index + 1,
            item.ProductId,
            item.ProductName,
            item.UnitPrice,
            item.Quantity
        });

        await connection.ExecuteAsync(
            new CommandDefinition(
                insertOrderItemsSql,
                orderItems,
                transaction: transaction,
                cancellationToken: cancellationToken));
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var connection = unitOfWork.Connection;
        var transaction = unitOfWork.Transaction;

        const string deleteOrderItemsSql =
            "DELETE FROM order_items WHERE order_id = @Id;";

        await connection.ExecuteAsync(
            new CommandDefinition(
                deleteOrderItemsSql,
                new { Id = id },
                transaction: transaction,
                cancellationToken: cancellationToken));

        const string deleteOrderSql =
            "DELETE FROM orders WHERE id = @Id;";

        var affectedRows = await connection.ExecuteAsync(
            new CommandDefinition(
                deleteOrderSql,
                new { Id = id },
                transaction: transaction,
                cancellationToken: cancellationToken));

        if (affectedRows == 0)
        {
            throw new KeyNotFoundException($"Order {id} was not found.");
        }
    }

    public async Task<Order?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        const string selectOrderSql = """
            SELECT id, customer_id AS CustomerId, status
            FROM orders
            WHERE id = @Id;
            """;

        var orderRow = await connection.QuerySingleOrDefaultAsync<OrderRow>(
            new CommandDefinition(
                selectOrderSql,
                new { Id = id },
                cancellationToken: cancellationToken));

        if (orderRow is null)
        {
            return null;
        }

        const string selectOrderItemsSql = """
            SELECT product_id AS ProductId,
                   product_name AS ProductName,
                   unit_price AS UnitPrice,
                   quantity AS Quantity
            FROM order_items
            WHERE order_id = @OrderId
            ORDER BY line_number;
            """;

        var itemRows = await connection.QueryAsync<OrderItemRow>(
            new CommandDefinition(
                selectOrderItemsSql,
                new { OrderId = id },
                cancellationToken: cancellationToken));

        if (!Enum.TryParse<OrderStatus>(orderRow.Status, ignoreCase: false, out var status))
        {
            throw new InvalidOperationException(
                $"Order {id} has an unknown status '{orderRow.Status}' in the database.");
        }

        var items = itemRows.Select(item =>
            new OrderItem(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity));

        return Order.Reconstitute(orderRow.Id, orderRow.CustomerId, status, items);
    }

    public async Task SaveAsync(Order order, CancellationToken cancellationToken = default)
    {
        var connection = unitOfWork.Connection;
        var transaction = unitOfWork.Transaction;

        const string updateOrderSql = """
            UPDATE orders
            SET customer_id = @CustomerId,
                status = @Status
            WHERE id = @Id;
            """;

        var affectedRows = await connection.ExecuteAsync(
            new CommandDefinition(
                updateOrderSql,
                new
                {
                    order.Id,
                    order.CustomerId,
                    Status = order.Status.ToString()
                },
                transaction: transaction,
                cancellationToken: cancellationToken));

        if (affectedRows == 0)
        {
            throw new KeyNotFoundException($"Order {order.Id} was not found.");
        }

        const string deleteOrderItemsSql = "DELETE FROM order_items WHERE order_id = @OrderId;";
        await connection.ExecuteAsync(
            new CommandDefinition(
                deleteOrderItemsSql,
                new { OrderId = order.Id },
                transaction: transaction,
                cancellationToken: cancellationToken));

        const string insertOrderItemsSql = """
            INSERT INTO order_items
                (order_id, line_number, product_id, product_name, unit_price, quantity)
            VALUES
                (@OrderId, @LineNumber, @ProductId, @ProductName, @UnitPrice, @Quantity);
            """;

        var orderItems = order.Items.Select((item, index) => new
        {
            OrderId = order.Id,
            LineNumber = index + 1,
            item.ProductId,
            item.ProductName,
            item.UnitPrice,
            item.Quantity
        });

        await connection.ExecuteAsync(
            new CommandDefinition(
                insertOrderItemsSql,
                orderItems,
                transaction: transaction,
                cancellationToken: cancellationToken));
    }

    private sealed class OrderRow
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    private sealed class OrderItemRow
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
