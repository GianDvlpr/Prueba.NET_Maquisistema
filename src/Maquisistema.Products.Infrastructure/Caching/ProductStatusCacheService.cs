using Maquisistema.Products.Application.Contracts;
using Microsoft.Extensions.Caching.Memory;

namespace Maquisistema.Products.Infrastructure.Caching;

public class ProductStatusCacheService : IProductStatusCacheService
{
    private const string CacheKey = "product-status-dictionary";
    private readonly IMemoryCache _memoryCache;

    public ProductStatusCacheService(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public Task<string> GetStatusNameAsync(int status, CancellationToken cancellationToken)
    {
        var dictionary = _memoryCache.GetOrCreate(CacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

            return new Dictionary<int, string>
            {
                { 1, "Active" },
                { 0, "Inactive" }
            };
        });

        return Task.FromResult(dictionary!.TryGetValue(status, out var value) ? value : "Unknown");
    }
}