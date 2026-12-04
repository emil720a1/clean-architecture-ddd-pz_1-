using System.Reflection;
using Dapper;
using Npgsql;

namespace Shop.Infrastructure.Persistence.Postgres;

public sealed class PostgresDatabaseMigrator(NpgsqlDataSource dataSource)
{
    private const string MigrationResourceMarker = ".Persistence.Postgres.Migrations.";

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            """
            CREATE TABLE IF NOT EXISTS schema_migrations (
                version    text PRIMARY KEY,
                applied_at timestamptz NOT NULL DEFAULT now()
            );
            """,
            cancellationToken: cancellationToken));

        var assembly = typeof(PostgresDatabaseMigrator).Assembly;
        var migrationResources = assembly.GetManifestResourceNames()
            .Where(name => name.Contains(MigrationResourceMarker, StringComparison.Ordinal)
                           && name.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        foreach (var resourceName in migrationResources)
        {
            var resourceFileName = resourceName[(resourceName.LastIndexOf(
                MigrationResourceMarker, StringComparison.Ordinal) + MigrationResourceMarker.Length)..];
            var version = Path.GetFileNameWithoutExtension(resourceFileName);

            var alreadyApplied = await connection.QuerySingleAsync<bool>(new CommandDefinition(
                "SELECT EXISTS (SELECT 1 FROM schema_migrations WHERE version = @Version);",
                new { Version = version },
                cancellationToken: cancellationToken));

            if (alreadyApplied)
            {
                continue;
            }

            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            await using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Migration resource '{resourceName}' was not found.");
            using var reader = new StreamReader(stream);
            var migrationSql = await reader.ReadToEndAsync(cancellationToken);

            await connection.ExecuteAsync(new CommandDefinition(
                migrationSql,
                transaction: transaction,
                cancellationToken: cancellationToken));

            await connection.ExecuteAsync(new CommandDefinition(
                "INSERT INTO schema_migrations (version) VALUES (@Version);",
                new { Version = version },
                transaction,
                cancellationToken: cancellationToken));

            await transaction.CommitAsync(cancellationToken);
        }
    }
}
