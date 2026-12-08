namespace Shop.Application.Abstractions;

public interface IUnitOfWork
{

    Task BeginTransactionAsync(
        CancellationToken cancellationToken = default);
    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);

    Task RollbackAsync(
        CancellationToken cancellationToken = default);
}