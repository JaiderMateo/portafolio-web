namespace Portfolio.Application.Common.Interfaces;

public interface IRateLimitService
{
    Task<bool> TryConsumeAsync(string key, int maxAttempts, TimeSpan window, CancellationToken cancellationToken = default);
}
