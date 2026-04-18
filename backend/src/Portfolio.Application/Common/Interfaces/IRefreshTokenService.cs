namespace Portfolio.Application.Common.Interfaces;

public interface IRefreshTokenService
{
    Task<string> IssueAsync(int userId, CancellationToken cancellationToken = default);
    Task<int?> ConsumeAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default);
}
