using Dapper;
using Npgsql;
using Shop.Application.Abstractions;
using Shop.Domain.Catalog;

namespace Shop.Infrastructure.Persistence.Postgres;

public sealed class PostgresProductRepository(
    NpgsqlDataSource dataSource) : IProductRepository
{
    public async Task<Product?> FindAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection =
            await dataSource.OpenConnectionAsync(cancellationToken);

        const string sql = """
                           SELECT id AS Id,
                                name AS Name,
                                price AS Price,
                                is_available AS IsAvailable,
                                stock_quantity AS StockQuantity
                           FROM products
                           WHERE id = @Id;
                           """;

        return await connection.QuerySingleOrDefaultAsync<Product>(
            new CommandDefinition(
                sql,
                new { Id = id },
                cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var connection =
            await dataSource.OpenConnectionAsync(cancellationToken);

        const string sql = """
                           SELECT id AS Id,
                                name AS Name,
                                price AS Price,
                                is_available AS IsAvailable,
                                stock_quantity AS StockQuantity
                           FROM products
                           ORDER BY name;
                           """;

        var products = await connection.QueryAsync<Product>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return products.ToList();
    }

    public async Task SaveAsync(Product product, CancellationToken cancellationToken = default)
    {
        await using var connection =
            await dataSource.OpenConnectionAsync(cancellationToken);

        const string sql = """
                           INSERT INTO products (id, name, price, is_available, stock_quantity)
                           VALUES (@Id, @Name, @Price, @IsAvailable, @StockQuantity)
                           ON CONFLICT (id) DO UPDATE
                           SET name = EXCLUDED.name,
                               price = EXCLUDED.price,
                               is_available = EXCLUDED.is_available,
                               stock_quantity = EXCLUDED.stock_quantity;
                           """;

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    product.Id,
                    product.Name,
                    product.Price,
                    product.IsAvailable,
                    product.StockQuantity
                },
                cancellationToken: cancellationToken));
    }
}
