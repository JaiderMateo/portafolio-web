using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;

namespace Portfolio.Application.Features;

public record LoginCommand(string Email, string Password, string ClientKey) : IRequest<LoginResponseDto?>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginHandler(
    IApplicationDbContext db,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwt,
    IRateLimitService rateLimit) : IRequestHandler<LoginCommand, LoginResponseDto?>
{
    public async Task<LoginResponseDto?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var allowed = await rateLimit.TryConsumeAsync("login:" + request.ClientKey, 5, TimeSpan.FromMinutes(15), cancellationToken).ConfigureAwait(false);
        if (!allowed) return null;

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.AdminUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Email.ToLower() == email, cancellationToken).ConfigureAwait(false);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            return null;

        var access = jwt.CreateAccessToken(user);
        return new LoginResponseDto(access, user.Id);
    }
}

public record IssueRefreshCommand(int UserId) : IRequest<string>;

public class IssueRefreshHandler(IRefreshTokenService refresh) : IRequestHandler<IssueRefreshCommand, string>
{
    public Task<string> Handle(IssueRefreshCommand request, CancellationToken cancellationToken) =>
        refresh.IssueAsync(request.UserId, cancellationToken);
}

public record RefreshAccessCommand(string RefreshToken) : IRequest<LoginResponseDto?>;

public class RefreshAccessHandler(
    IApplicationDbContext db,
    IRefreshTokenService refresh,
    IJwtTokenService jwt) : IRequestHandler<RefreshAccessCommand, LoginResponseDto?>
{
    public async Task<LoginResponseDto?> Handle(RefreshAccessCommand request, CancellationToken cancellationToken)
    {
        var userId = await refresh.ConsumeAsync(request.RefreshToken, cancellationToken).ConfigureAwait(false);
        if (userId is null) return null;
        var user = await db.AdminUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false);
        if (user is null) return null;
        return new LoginResponseDto(jwt.CreateAccessToken(user), user.Id);
    }
}
