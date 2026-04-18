using Portfolio.Application.Common.Interfaces;
using StackExchange.Redis;

namespace Portfolio.Infrastructure.Cache;

public class RedisRefreshTokenService(IConnectionMultiplexer redis, TimeSpan ttl) : IRefreshTokenService
{
    private const string Prefix = "portfolio:refresh:";

    public async Task<string> IssueAsync(int userId, CancellationToken cancellationToken = default)
    {
        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).TrimEnd('=');
        var db = redis.GetDatabase();
        await db.StringSetAsync(Prefix + token, userId.ToString(), ttl).ConfigureAwait(false);
        return token;
    }

    public async Task<int?> ConsumeAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return null;
        var db = redis.GetDatabase();
        var val = await db.StringGetAsync(Prefix + refreshToken).ConfigureAwait(false);
        if (!val.HasValue) return null;
        return int.TryParse(val!, out var id) ? id : null;
    }

    public async Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return;
        await redis.GetDatabase().KeyDeleteAsync(Prefix + refreshToken).ConfigureAwait(false);
    }
}
