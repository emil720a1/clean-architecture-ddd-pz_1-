using Shop.Domain.Catalog;

namespace Shop.Application.Abstractions;

public interface IProductCatalog
{
    Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product?> FindAsync(Guid id, CancellationToken cancellationToken = default);
}
