using Shop.Application.Abstractions;
using Shop.Application.Orders;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Shop.Infrastructure.Caching;

public class MemcachedOrderCache(
    IDistributedCache cache) : IOrderCache
{
    public async Task<OrderDto?> GetAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var key = $"order:{orderId}";
        var json = await cache.GetStringAsync(key, cancellationToken);

        if (json is null)
        {
            return null;
        }

        return JsonSerializer.Deserialize<OrderDto>(json);
    }

    public async Task SetAsync(
        Guid orderId,
        OrderDto order,
        TimeSpan timeToLive,
        CancellationToken cancellationToken)
    {
        var key = $"order:{orderId}";
        var json = JsonSerializer.Serialize(order);

        var options = new DistributedCacheEntryOptions()
        {
            AbsoluteExpirationRelativeToNow = timeToLive
        };

        await cache.SetStringAsync(key, json, options, cancellationToken);
    }

    public Task RemoveAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var key = $"order:{orderId}";
        return cache.RemoveAsync(key, cancellationToken);
    }
}