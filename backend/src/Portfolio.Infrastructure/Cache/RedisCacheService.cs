using System.Text.Json;
using Portfolio.Application.Common.Interfaces;
using StackExchange.Redis;

namespace Portfolio.Infrastructure.Cache;

public class RedisCacheService(IConnectionMultiplexer redis) : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        var db = redis.GetDatabase();
        var val = await db.StringGetAsync(key).ConfigureAwait(false);
        if (!val.HasValue) return null;
        return JsonSerializer.Deserialize<T>(val!, JsonOptions);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? ttl, CancellationToken cancellationToken = default) where T : class
    {
        var db = redis.GetDatabase();
        var json = JsonSerializer.Serialize(value, JsonOptions);
        if (ttl.HasValue)
            await db.StringSetAsync(key, json, ttl.Value).ConfigureAwait(false);
        else
            await db.StringSetAsync(key, json).ConfigureAwait(false);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        var db = redis.GetDatabase();
        await db.KeyDeleteAsync(key).ConfigureAwait(false);
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        var server = redis.GetServers().FirstOrDefault();
        if (server is null) return;
        await foreach (var key in server.KeysAsync(pattern: prefix + "*"))
            await redis.GetDatabase().KeyDeleteAsync(key).ConfigureAwait(false);
    }
}
