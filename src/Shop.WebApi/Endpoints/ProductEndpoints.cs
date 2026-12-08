using Shop.Application.Abstractions;
using Shop.Application.Catalog;

namespace Shop.WebApi.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(
            "/api/products",
            async (IProductCatalog catalog, CancellationToken ct) =>
            {
                var products = await catalog.GetAllAsync(ct);
                var response = products.Select(ProductDtoMapper.ToDto).ToArray();
                return Results.Ok(response);
            });

        return endpoints;
    }
}
