using Npgsql;
using Shop.Application.Abstractions;

namespace Shop.Infrastructure.Persistence.Postgres;

public sealed class PostgresUnitOfWork(
    NpgsqlDataSource dataSource) : IUnitOfWork, IAsyncDisposable
{
    private NpgsqlConnection? _connection;
    private NpgsqlTransaction? _transaction;

    public NpgsqlConnection Connection =>
        _connection ?? throw new InvalidOperationException(
            "Transaction has not been started.");

    public NpgsqlTransaction Transaction =>
        _transaction ?? throw new InvalidOperationException(
            "Transaction has not been started.");

    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
            throw new InvalidOperationException("A transaction is already active.");

        _connection = await dataSource.OpenConnectionAsync(cancellationToken);
        try
        {
            _transaction = await _connection.BeginTransactionAsync(cancellationToken);
        }
        catch
        {
            await _connection.DisposeAsync();
            _connection = null;
            throw;
        }
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var transaction = Transaction;

        try
        {
            await transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await DisposeResourcesAsync();
        }
    }

    public async Task RollbackAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            return;

        var transaction = _transaction;

        try
        {
            await transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await DisposeResourcesAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            try
            {
                await _transaction.RollbackAsync();
            }
            finally
            {
                await DisposeResourcesAsync();
            }
        }
        else
        {
            await DisposeResourcesAsync();
        }
    }

    private async Task DisposeResourcesAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }
    }
}
