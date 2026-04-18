using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Infrastructure.Persistence;
using Serilog;

namespace Portfolio.API;

public static class AdminSeed
{
    public static async Task RunAsync(IServiceProvider services, IConfiguration config)
    {
        var email = config["ADMIN_EMAIL"] ?? Environment.GetEnvironmentVariable("ADMIN_EMAIL") ?? "admin@example.com";
        var password = config["ADMIN_PASSWORD"] ?? Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "ChangeMe!123";
        var db = services.GetRequiredService<AppDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher>();
        if (await db.AdminUsers.AnyAsync().ConfigureAwait(false))
        {
            Log.Information("Admin user already exists; skipping seed.");
            return;
        }

        db.AdminUsers.Add(new AdminUser
        {
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = hasher.Hash(password),
            Name = "Administrator",
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync().ConfigureAwait(false);
        Log.Information("Admin user created: {Email}", email);
    }
}
