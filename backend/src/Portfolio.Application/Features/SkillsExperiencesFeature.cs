using MediatR;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Features;

public record ListSkillsQuery(string? Category) : IRequest<IReadOnlyList<SkillDto>>;

public class ListSkillsHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<ListSkillsQuery, IReadOnlyList<SkillDto>>
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(60);

    public async Task<IReadOnlyList<SkillDto>> Handle(ListSkillsQuery request, CancellationToken cancellationToken)
    {
        var key = "portfolio:skills:" + (request.Category ?? "all");
        var cached = await cache.GetAsync<List<SkillDto>>(key, cancellationToken).ConfigureAwait(false);
        if (cached is not null) return cached;

        var q = db.Skills.AsNoTracking().OrderBy(s => s.OrderIndex);
        var list = await q.ToListAsync(cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(request.Category) &&
            Enum.TryParse<SkillCategory>(request.Category, true, out var cat))
            list = list.Where(s => s.Category == cat).ToList();

        var dto = list.Select(s => new SkillDto(s.Id, s.Name, s.Category.ToString().ToLowerInvariant(), s.IconName, s.Proficiency, s.OrderIndex)).ToList();
        await cache.SetAsync(key, dto, Ttl, cancellationToken).ConfigureAwait(false);
        return dto;
    }
}

public record ListExperiencesQuery : IRequest<IReadOnlyList<ExperienceDto>>;

public class ListExperiencesHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<ListExperiencesQuery, IReadOnlyList<ExperienceDto>>
{
    private const string Key = "portfolio:experiences:all";
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(60);

    public async Task<IReadOnlyList<ExperienceDto>> Handle(ListExperiencesQuery request, CancellationToken cancellationToken)
    {
        var cached = await cache.GetAsync<List<ExperienceDto>>(Key, cancellationToken).ConfigureAwait(false);
        if (cached is not null) return cached;

        var list = await db.Experiences.AsNoTracking()
            .OrderByDescending(e => e.Current)
            .ThenByDescending(e => e.StartDate)
            .ToListAsync(cancellationToken).ConfigureAwait(false);

        var dto = list.Select(e => new ExperienceDto(
            e.Id, e.Company, e.Role, e.Description, e.StartDate, e.EndDate, e.Current, e.TechStack, e.OrderIndex)).ToList();
        await cache.SetAsync(Key, dto, Ttl, cancellationToken).ConfigureAwait(false);
        return dto;
    }
}
