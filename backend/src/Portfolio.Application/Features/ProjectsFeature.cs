using System.Security.Cryptography;
using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Features;

public record ListProjectsQuery(bool? Featured, string? Tech) : IRequest<IReadOnlyList<ProjectDto>>;

public class ListProjectsHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<ListProjectsQuery, IReadOnlyList<ProjectDto>>
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(10);

    public async Task<IReadOnlyList<ProjectDto>> Handle(ListProjectsQuery request, CancellationToken cancellationToken)
    {
        var key = "portfolio:projects:" + CacheHash(request.Featured, request.Tech);
        var cached = await cache.GetAsync<List<ProjectDto>>(key, cancellationToken).ConfigureAwait(false);
        if (cached is not null) return cached;

        var q = db.Projects.AsNoTracking().OrderBy(p => p.OrderIndex).ThenByDescending(p => p.CreatedAt);
        var list = await q.ToListAsync(cancellationToken).ConfigureAwait(false);
        if (request.Featured == true)
            list = list.Where(p => p.Featured).ToList();
        if (!string.IsNullOrWhiteSpace(request.Tech))
            list = list.Where(p => p.TechStack.Contains(request.Tech, StringComparer.OrdinalIgnoreCase)).ToList();

        var dto = list.Select(Map).ToList();
        await cache.SetAsync(key, dto, Ttl, cancellationToken).ConfigureAwait(false);
        return dto;
    }

    private static string CacheHash(bool? featured, string? tech)
    {
        var raw = $"{featured}|{tech?.ToLowerInvariant()}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes)[..16];
    }

    private static ProjectDto Map(Project p) => new(
        p.Id, p.Title, p.Slug, p.Description, p.LongDescription, p.TechStack,
        p.GitHubUrl, p.DemoUrl, p.ImageUrl, p.Featured, p.OrderIndex, p.CreatedAt);
}

public record GetProjectBySlugQuery(string Slug) : IRequest<ProjectDto?>;

public class GetProjectBySlugHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<GetProjectBySlugQuery, ProjectDto?>
{
    public async Task<ProjectDto?> Handle(GetProjectBySlugQuery request, CancellationToken cancellationToken)
    {
        var key = "portfolio:project:" + request.Slug.ToLowerInvariant();
        var cached = await cache.GetAsync<ProjectDto>(key, cancellationToken).ConfigureAwait(false);
        if (cached is not null) return cached;

        var p = await db.Projects.AsNoTracking().FirstOrDefaultAsync(x => x.Slug == request.Slug, cancellationToken).ConfigureAwait(false);
        if (p is null) return null;
        var dto = new ProjectDto(
            p.Id, p.Title, p.Slug, p.Description, p.LongDescription, p.TechStack,
            p.GitHubUrl, p.DemoUrl, p.ImageUrl, p.Featured, p.OrderIndex, p.CreatedAt);
        await cache.SetAsync(key, dto, TimeSpan.FromMinutes(10), cancellationToken).ConfigureAwait(false);
        return dto;
    }
}
