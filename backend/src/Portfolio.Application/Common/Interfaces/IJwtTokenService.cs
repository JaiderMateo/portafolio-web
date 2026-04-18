using Portfolio.Domain.Entities;

namespace Portfolio.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string CreateAccessToken(AdminUser user);
}
