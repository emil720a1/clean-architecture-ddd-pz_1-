using Shop.Domain.Catalog;

namespace Shop.Application.Catalog;

public sealed record ProductDto(
    Guid Id,
    string Name,
    decimal Price,
    bool IsAvailable,
    int StockQuantity);

public static class ProductDtoMapper
{
    public static ProductDto ToDto(Product product) => new(
        product.Id,
        product.Name,
        product.Price,
        product.IsAvailable,
        product.StockQuantity);
}
