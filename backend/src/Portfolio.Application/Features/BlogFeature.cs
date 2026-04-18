using MediatR;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;

namespace Portfolio.Application.Features;

public record ListBlogPostsQuery(int Page, int Limit, string? Tag) : IRequest<(IReadOnlyList<BlogPostListDto> Items, int Total)>;

public class ListBlogPostsHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<ListBlogPostsQuery, (IReadOnlyList<BlogPostListDto> Items, int Total)>
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public async Task<(IReadOnlyList<BlogPostListDto> Items, int Total)> Handle(ListBlogPostsQuery request, CancellationToken cancellationToken)
    {
        var key = $"portfolio:blog:{request.Page}:{request.Limit}:{request.Tag ?? ""}";
        var cached = await cache.GetAsync<BlogListCache>(key, cancellationToken).ConfigureAwait(false);
        if (cached is not null) return (cached.Items, cached.Total);

        var q = db.BlogPosts.AsNoTracking().Where(b => b.Published);
        if (!string.IsNullOrWhiteSpace(request.Tag))
            q = q.Where(b => b.Tags.Contains(request.Tag));
        q = q.OrderByDescending(b => b.PublishedAt);
        var total = await q.CountAsync(cancellationToken).ConfigureAwait(false);
        var items = await q.Skip((request.Page - 1) * request.Limit).Take(request.Limit)
            .Select(b => new BlogPostListDto(b.Id, b.Title, b.Slug, b.Excerpt, b.Tags, b.CoverImageUrl, b.PublishedAt, b.ReadingTimeMin))
            .ToListAsync(cancellationToken).ConfigureAwait(false);

        await cache.SetAsync(key, new BlogListCache(items, total), Ttl, cancellationToken).ConfigureAwait(false);
        return (items, total);
    }
}

public sealed record BlogListCache(List<BlogPostListDto> Items, int Total);

public record GetBlogPostBySlugQuery(string Slug) : IRequest<BlogPostDetailDto?>;

public class GetBlogPostBySlugHandler(IApplicationDbContext db) : IRequestHandler<GetBlogPostBySlugQuery, BlogPostDetailDto?>
{
    public async Task<BlogPostDetailDto?> Handle(GetBlogPostBySlugQuery request, CancellationToken cancellationToken)
    {
        var b = await db.BlogPosts.AsNoTracking()
            .Where(x => x.Slug == request.Slug && x.Published)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        if (b is null) return null;
        return new BlogPostDetailDto(b.Id, b.Title, b.Slug, b.Excerpt, b.Content, b.Tags, b.CoverImageUrl, b.PublishedAt, b.ReadingTimeMin, b.UpdatedAt);
    }
}

public record ListBlogTagsQuery : IRequest<IReadOnlyList<string>>;

public class ListBlogTagsHandler(IApplicationDbContext db) : IRequestHandler<ListBlogTagsQuery, IReadOnlyList<string>>
{
    public async Task<IReadOnlyList<string>> Handle(ListBlogTagsQuery request, CancellationToken cancellationToken)
    {
        var posts = await db.BlogPosts.AsNoTracking().Where(b => b.Published).Select(b => b.Tags).ToListAsync(cancellationToken).ConfigureAwait(false);
        return posts.SelectMany(t => t).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(t => t).ToList();
    }
}
