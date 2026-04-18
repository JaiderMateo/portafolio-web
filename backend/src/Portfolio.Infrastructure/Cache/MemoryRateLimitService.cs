using System.Collections.Concurrent;
using Portfolio.Application.Common.Interfaces;

namespace Portfolio.Infrastructure.Cache;

public class MemoryRateLimitService : IRateLimitService
{
    private readonly ConcurrentDictionary<string, (int Count, DateTime WindowStart)> _state = new();

    public Task<bool> TryConsumeAsync(string key, int maxAttempts, TimeSpan window, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        _state.AddOrUpdate(
            key,
            _ => (1, now),
            (_, old) =>
            {
                if (now - old.WindowStart > window)
                    return (1, now);
                return (old.Count + 1, old.WindowStart);
            });
        var s = _state[key];
        return Task.FromResult(s.Count <= maxAttempts);
    }
}
