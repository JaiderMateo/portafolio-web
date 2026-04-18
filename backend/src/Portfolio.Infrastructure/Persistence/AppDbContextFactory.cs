using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Portfolio.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("PORTFOLIO_DESIGN_PG")
                 ?? "Host=127.0.0.1;Port=5432;Database=portfolio;Username=portfolio_user;Password=dev";
        var o = new DbContextOptionsBuilder<AppDbContext>();
        o.UseNpgsql(cs);
        return new AppDbContext(o.Options);
    }
}
