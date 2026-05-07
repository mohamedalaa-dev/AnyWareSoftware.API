using AnyWareSoftware.Application.Common;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace AnyWareSoftware.Infrastructure.Redis
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(IDistributedCache cache) => _cache = cache;

        public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        {
            var data = await _cache.GetStringAsync(key, ct);
            return data is null ? default : JsonSerializer.Deserialize<T>(data);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiry ?? TimeSpan.FromMinutes(10)
            };
            await _cache.SetStringAsync(key, JsonSerializer.Serialize(value), options, ct);
        }
        public Task RemoveAsync(string key, CancellationToken ct = default) =>
       _cache.RemoveAsync(key, ct);
    }
}
