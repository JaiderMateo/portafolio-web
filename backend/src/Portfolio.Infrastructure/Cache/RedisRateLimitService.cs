using Portfolio.Application.Common.Interfaces;
using StackExchange.Redis;

namespace Portfolio.Infrastructure.Cache;

public class RedisRateLimitService(IConnectionMultiplexer redis) : IRateLimitService
{
    public async Task<bool> TryConsumeAsync(string key, int maxAttempts, TimeSpan window, CancellationToken cancellationToken = default)
    {
        var db = redis.GetDatabase();
        var count = await db.StringIncrementAsync(key).ConfigureAwait(false);
        if (count == 1)
            await db.KeyExpireAsync(key, window).ConfigureAwait(false);
        return count <= maxAttempts;
    }
}
