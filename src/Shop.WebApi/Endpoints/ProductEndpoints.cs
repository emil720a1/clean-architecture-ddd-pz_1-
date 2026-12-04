using Shop.Application.Abstractions;

namespace Shop.WebApi.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(
            "/api/products",
            async (IProductCatalog catalog, CancellationToken ct) =>
                Results.Ok(await catalog.GetAllAsync(ct)));

        return endpoints;
    }
}
