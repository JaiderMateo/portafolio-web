using System.Collections.Concurrent;
using Portfolio.Application.Common.Interfaces;

namespace Portfolio.Infrastructure.Cache;

public class MemoryRefreshTokenService : IRefreshTokenService
{
    private readonly ConcurrentDictionary<string, int> _tokens = new();

    public Task<string> IssueAsync(int userId, CancellationToken cancellationToken = default)
    {
        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).TrimEnd('=');
        _tokens[token] = userId;
        return Task.FromResult(token);
    }

    public Task<int?> ConsumeAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return Task.FromResult<int?>(null);
        return Task.FromResult(_tokens.TryGetValue(refreshToken, out var id) ? id : (int?)null);
    }

    public Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(refreshToken))
            _tokens.TryRemove(refreshToken, out _);
        return Task.CompletedTask;
    }
}
