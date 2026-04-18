using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Infrastructure.Auth;
using Portfolio.Infrastructure.Cache;
using Portfolio.Infrastructure.Email;
using Portfolio.Infrastructure.Jobs;
using Portfolio.Infrastructure.Persistence;
using StackExchange.Redis;

namespace Portfolio.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("DefaultConnection")
                 ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required");
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(cs));
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        var redisCs = configuration["Redis:ConnectionString"];
        if (!string.IsNullOrWhiteSpace(redisCs))
        {
            services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisCs));
            services.AddSingleton<ICacheService, RedisCacheService>();
            services.AddSingleton<IRateLimitService, RedisRateLimitService>();
            var jwtDays = configuration.GetValue("Jwt:RefreshTokenExpirationDays", 7);
            services.AddSingleton<IRefreshTokenService>(sp =>
                new RedisRefreshTokenService(sp.GetRequiredService<IConnectionMultiplexer>(), TimeSpan.FromDays(jwtDays)));
        }
        else
        {
            services.AddSingleton<ICacheService, NullCacheService>();
            services.AddSingleton<IRateLimitService, MemoryRateLimitService>();
            services.AddSingleton<IRefreshTokenService, MemoryRefreshTokenService>();
        }

        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<IContactNotificationQueue, HangfireContactNotificationQueue>();
        services.AddScoped<ContactNotificationJob>();

        services.AddHangfire(c => c
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(o => o.UseNpgsqlConnection(cs)));

        services.AddHangfireServer();

        return services;
    }
}
