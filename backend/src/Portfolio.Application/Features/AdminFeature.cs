using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Features;

public record AdminDashboardQuery : IRequest<AdminDashboardDto>;

public class AdminDashboardHandler(IApplicationDbContext db) : IRequestHandler<AdminDashboardQuery, AdminDashboardDto>
{
    public async Task<AdminDashboardDto> Handle(AdminDashboardQuery request, CancellationToken cancellationToken)
    {
        var projects = await db.Projects.CountAsync(cancellationToken).ConfigureAwait(false);
        var posts = await db.BlogPosts.CountAsync(cancellationToken).ConfigureAwait(false);
        var unread = await db.ContactMessages.CountAsync(m => !m.Read, cancellationToken).ConfigureAwait(false);
        return new AdminDashboardDto(projects, posts, unread);
    }
}

public record AdminListProjectsQuery : IRequest<IReadOnlyList<ProjectDto>>;

public class AdminListProjectsHandler(IApplicationDbContext db) : IRequestHandler<AdminListProjectsQuery, IReadOnlyList<ProjectDto>>
{
    public async Task<IReadOnlyList<ProjectDto>> Handle(AdminListProjectsQuery request, CancellationToken cancellationToken)
    {
        var list = await db.Projects.AsNoTracking().OrderBy(p => p.OrderIndex).ToListAsync(cancellationToken).ConfigureAwait(false);
        return list.Select(p => new ProjectDto(
            p.Id, p.Title, p.Slug, p.Description, p.LongDescription, p.TechStack,
            p.GitHubUrl, p.DemoUrl, p.ImageUrl, p.Featured, p.OrderIndex, p.CreatedAt)).ToList();
    }
}

public record AdminSaveProjectCommand(
    int? Id,
    string Title,
    string Slug,
    string Description,
    string LongDescription,
    List<string> TechStack,
    string? GitHubUrl,
    string? DemoUrl,
    string? ImageUrl,
    bool Featured,
    int OrderIndex) : IRequest<int>;

public class AdminSaveProjectHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<AdminSaveProjectCommand, int>
{
    public async Task<int> Handle(AdminSaveProjectCommand request, CancellationToken cancellationToken)
    {
        Project entity;
        if (request.Id is > 0)
        {
            entity = await db.Projects.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken).ConfigureAwait(false)
                     ?? throw new KeyNotFoundException("Project not found");
        }
        else
        {
            entity = new Project { CreatedAt = DateTime.UtcNow };
            db.Projects.Add(entity);
        }

        entity.Title = request.Title;
        entity.Slug = request.Slug;
        entity.Description = request.Description;
        entity.LongDescription = request.LongDescription;
        entity.TechStack = request.TechStack;
        entity.GitHubUrl = request.GitHubUrl;
        entity.DemoUrl = request.DemoUrl;
        entity.ImageUrl = request.ImageUrl;
        entity.Featured = request.Featured;
        entity.OrderIndex = request.OrderIndex;

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await cache.RemoveByPrefixAsync("portfolio:projects:").ConfigureAwait(false);
        await cache.RemoveAsync("portfolio:project:" + entity.Slug.ToLowerInvariant()).ConfigureAwait(false);
        return entity.Id;
    }
}

public record AdminDeleteProjectCommand(int Id) : IRequest<Unit>;

public class AdminDeleteProjectHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<AdminDeleteProjectCommand, Unit>
{
    public async Task<Unit> Handle(AdminDeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var p = await db.Projects.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken).ConfigureAwait(false);
        if (p is null) return Unit.Value;
        var slug = p.Slug.ToLowerInvariant();
        db.Projects.Remove(p);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await cache.RemoveByPrefixAsync("portfolio:projects:").ConfigureAwait(false);
        await cache.RemoveAsync("portfolio:project:" + slug).ConfigureAwait(false);
        return Unit.Value;
    }
}

public record AdminListBlogQuery : IRequest<IReadOnlyList<BlogPostListDto>>;

public class AdminListBlogHandler(IApplicationDbContext db) : IRequestHandler<AdminListBlogQuery, IReadOnlyList<BlogPostListDto>>
{
    public async Task<IReadOnlyList<BlogPostListDto>> Handle(AdminListBlogQuery request, CancellationToken cancellationToken)
    {
        var list = await db.BlogPosts.AsNoTracking().OrderByDescending(b => b.UpdatedAt).ToListAsync(cancellationToken).ConfigureAwait(false);
        return list.Select(b => new BlogPostListDto(b.Id, b.Title, b.Slug, b.Excerpt, b.Tags, b.CoverImageUrl, b.PublishedAt, b.ReadingTimeMin)).ToList();
    }
}

public record AdminGetBlogQuery(int Id) : IRequest<BlogPostDetailDto?>;

public class AdminGetBlogHandler(IApplicationDbContext db) : IRequestHandler<AdminGetBlogQuery, BlogPostDetailDto?>
{
    public async Task<BlogPostDetailDto?> Handle(AdminGetBlogQuery request, CancellationToken cancellationToken)
    {
        var b = await db.BlogPosts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken).ConfigureAwait(false);
        if (b is null) return null;
        return new BlogPostDetailDto(b.Id, b.Title, b.Slug, b.Excerpt, b.Content, b.Tags, b.CoverImageUrl, b.PublishedAt, b.ReadingTimeMin, b.UpdatedAt);
    }
}

public record AdminSaveBlogCommand(
    int? Id,
    string Title,
    string Slug,
    string Excerpt,
    string Content,
    List<string> Tags,
    string? CoverImageUrl,
    bool Published,
    DateTime? PublishedAt,
    int ReadingTimeMin) : IRequest<int>;

public class AdminSaveBlogHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<AdminSaveBlogCommand, int>
{
    public async Task<int> Handle(AdminSaveBlogCommand request, CancellationToken cancellationToken)
    {
        BlogPost entity;
        if (request.Id is > 0)
        {
            entity = await db.BlogPosts.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken).ConfigureAwait(false)
                     ?? throw new KeyNotFoundException("Post not found");
        }
        else
        {
            entity = new BlogPost { CreatedAt = DateTime.UtcNow };
            db.BlogPosts.Add(entity);
        }

        entity.Title = request.Title;
        entity.Slug = request.Slug;
        entity.Excerpt = request.Excerpt;
        entity.Content = request.Content;
        entity.Tags = request.Tags;
        entity.CoverImageUrl = request.CoverImageUrl;
        entity.Published = request.Published;
        entity.PublishedAt = request.Published ? request.PublishedAt ?? DateTime.UtcNow : null;
        entity.ReadingTimeMin = request.ReadingTimeMin;
        entity.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await cache.RemoveByPrefixAsync("portfolio:blog:").ConfigureAwait(false);
        return entity.Id;
    }
}

public record AdminDeleteBlogCommand(int Id) : IRequest<Unit>;

public class AdminDeleteBlogHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<AdminDeleteBlogCommand, Unit>
{
    public async Task<Unit> Handle(AdminDeleteBlogCommand request, CancellationToken cancellationToken)
    {
        var b = await db.BlogPosts.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken).ConfigureAwait(false);
        if (b is null) return Unit.Value;
        db.BlogPosts.Remove(b);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await cache.RemoveByPrefixAsync("portfolio:blog:").ConfigureAwait(false);
        return Unit.Value;
    }
}

public record AdminListSkillsQuery : IRequest<IReadOnlyList<SkillDto>>;

public class AdminListSkillsHandler(IApplicationDbContext db) : IRequestHandler<AdminListSkillsQuery, IReadOnlyList<SkillDto>>
{
    public async Task<IReadOnlyList<SkillDto>> Handle(AdminListSkillsQuery request, CancellationToken cancellationToken)
    {
        var list = await db.Skills.AsNoTracking().OrderBy(s => s.OrderIndex).ToListAsync(cancellationToken).ConfigureAwait(false);
        return list.Select(s => new SkillDto(s.Id, s.Name, s.Category.ToString().ToLowerInvariant(), s.IconName, s.Proficiency, s.OrderIndex)).ToList();
    }
}

public record AdminSaveSkillCommand(int? Id, string Name, string Category, string IconName, int Proficiency, int OrderIndex) : IRequest<int>;

public class AdminSaveSkillHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<AdminSaveSkillCommand, int>
{
    public async Task<int> Handle(AdminSaveSkillCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<SkillCategory>(request.Category, true, out var cat))
            cat = SkillCategory.Other;

        Skill entity;
        if (request.Id is > 0)
        {
            entity = await db.Skills.FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken).ConfigureAwait(false)
                     ?? throw new KeyNotFoundException("Skill not found");
        }
        else
        {
            entity = new Skill();
            db.Skills.Add(entity);
        }

        entity.Name = request.Name;
        entity.Category = cat;
        entity.IconName = request.IconName;
        entity.Proficiency = request.Proficiency;
        entity.OrderIndex = request.OrderIndex;

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await cache.RemoveByPrefixAsync("portfolio:skills:").ConfigureAwait(false);
        return entity.Id;
    }
}

public record AdminDeleteSkillCommand(int Id) : IRequest<Unit>;

public class AdminDeleteSkillHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<AdminDeleteSkillCommand, Unit>
{
    public async Task<Unit> Handle(AdminDeleteSkillCommand request, CancellationToken cancellationToken)
    {
        var s = await db.Skills.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken).ConfigureAwait(false);
        if (s is null) return Unit.Value;
        db.Skills.Remove(s);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await cache.RemoveByPrefixAsync("portfolio:skills:").ConfigureAwait(false);
        return Unit.Value;
    }
}

public record AdminListExperiencesQuery : IRequest<IReadOnlyList<ExperienceDto>>;

public class AdminListExperiencesHandler(IApplicationDbContext db) : IRequestHandler<AdminListExperiencesQuery, IReadOnlyList<ExperienceDto>>
{
    public async Task<IReadOnlyList<ExperienceDto>> Handle(AdminListExperiencesQuery request, CancellationToken cancellationToken)
    {
        var list = await db.Experiences.AsNoTracking().OrderByDescending(e => e.StartDate).ToListAsync(cancellationToken).ConfigureAwait(false);
        return list.Select(e => new ExperienceDto(
            e.Id, e.Company, e.Role, e.Description, e.StartDate, e.EndDate, e.Current, e.TechStack, e.OrderIndex)).ToList();
    }
}

public record AdminSaveExperienceCommand(
    int? Id,
    string Company,
    string Role,
    string Description,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool Current,
    List<string> TechStack,
    int OrderIndex) : IRequest<int>;

public class AdminSaveExperienceHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<AdminSaveExperienceCommand, int>
{
    public async Task<int> Handle(AdminSaveExperienceCommand request, CancellationToken cancellationToken)
    {
        Experience entity;
        if (request.Id is > 0)
        {
            entity = await db.Experiences.FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken).ConfigureAwait(false)
                     ?? throw new KeyNotFoundException("Experience not found");
        }
        else
        {
            entity = new Experience();
            db.Experiences.Add(entity);
        }

        entity.Company = request.Company;
        entity.Role = request.Role;
        entity.Description = request.Description;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.Current = request.Current;
        entity.TechStack = request.TechStack;
        entity.OrderIndex = request.OrderIndex;

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await cache.RemoveAsync("portfolio:experiences:all").ConfigureAwait(false);
        return entity.Id;
    }
}

public record AdminDeleteExperienceCommand(int Id) : IRequest<Unit>;

public class AdminDeleteExperienceHandler(IApplicationDbContext db, ICacheService cache) : IRequestHandler<AdminDeleteExperienceCommand, Unit>
{
    public async Task<Unit> Handle(AdminDeleteExperienceCommand request, CancellationToken cancellationToken)
    {
        var e = await db.Experiences.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken).ConfigureAwait(false);
        if (e is null) return Unit.Value;
        db.Experiences.Remove(e);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await cache.RemoveAsync("portfolio:experiences:all").ConfigureAwait(false);
        return Unit.Value;
    }
}

public record AdminListTestimonialsQuery : IRequest<IReadOnlyList<TestimonialDto>>;

public class AdminListTestimonialsHandler(IApplicationDbContext db) : IRequestHandler<AdminListTestimonialsQuery, IReadOnlyList<TestimonialDto>>
{
    public async Task<IReadOnlyList<TestimonialDto>> Handle(AdminListTestimonialsQuery request, CancellationToken cancellationToken)
    {
        var list = await db.Testimonials.AsNoTracking().OrderBy(t => t.OrderIndex).ToListAsync(cancellationToken).ConfigureAwait(false);
        return list.Select(t => new TestimonialDto(t.Id, t.Name, t.Role, t.Company, t.AvatarUrl, t.Content, t.Rating, t.OrderIndex)).ToList();
    }
}

public record AdminSaveTestimonialCommand(
    int? Id,
    string Name,
    string Role,
    string Company,
    string? AvatarUrl,
    string Content,
    int Rating,
    int OrderIndex,
    bool Visible) : IRequest<int>;

public class AdminSaveTestimonialHandler(IApplicationDbContext db) : IRequestHandler<AdminSaveTestimonialCommand, int>
{
    public async Task<int> Handle(AdminSaveTestimonialCommand request, CancellationToken cancellationToken)
    {
        Testimonial entity;
        if (request.Id is > 0)
        {
            entity = await db.Testimonials.FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken).ConfigureAwait(false)
                     ?? throw new KeyNotFoundException("Testimonial not found");
        }
        else
        {
            entity = new Testimonial();
            db.Testimonials.Add(entity);
        }

        entity.Name = request.Name;
        entity.Role = request.Role;
        entity.Company = request.Company;
        entity.AvatarUrl = request.AvatarUrl;
        entity.Content = request.Content;
        entity.Rating = request.Rating;
        entity.OrderIndex = request.OrderIndex;
        entity.Visible = request.Visible;

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entity.Id;
    }
}

public record AdminDeleteTestimonialCommand(int Id) : IRequest<Unit>;

public class AdminDeleteTestimonialHandler(IApplicationDbContext db) : IRequestHandler<AdminDeleteTestimonialCommand, Unit>
{
    public async Task<Unit> Handle(AdminDeleteTestimonialCommand request, CancellationToken cancellationToken)
    {
        var t = await db.Testimonials.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken).ConfigureAwait(false);
        if (t is null) return Unit.Value;
        db.Testimonials.Remove(t);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

public record AdminListMessagesQuery : IRequest<IReadOnlyList<ContactMessageDto>>;

public class AdminListMessagesHandler(IApplicationDbContext db) : IRequestHandler<AdminListMessagesQuery, IReadOnlyList<ContactMessageDto>>
{
    public async Task<IReadOnlyList<ContactMessageDto>> Handle(AdminListMessagesQuery request, CancellationToken cancellationToken)
    {
        var list = await db.ContactMessages.AsNoTracking().OrderByDescending(m => m.CreatedAt).ToListAsync(cancellationToken).ConfigureAwait(false);
        return list.Select(m => new ContactMessageDto(m.Id, m.Name, m.Email, m.Subject, m.Message, m.Read, m.CreatedAt)).ToList();
    }
}

public record AdminPatchMessageCommand(int Id, bool Read) : IRequest<Unit>;

public class AdminPatchMessageHandler(IApplicationDbContext db) : IRequestHandler<AdminPatchMessageCommand, Unit>
{
    public async Task<Unit> Handle(AdminPatchMessageCommand request, CancellationToken cancellationToken)
    {
        var m = await db.ContactMessages.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken).ConfigureAwait(false);
        if (m is null) return Unit.Value;
        m.Read = request.Read;
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

public record AdminGetSettingsQuery : IRequest<Dictionary<string, JsonElement>>;

public class AdminGetSettingsHandler(IMediator mediator) : IRequestHandler<AdminGetSettingsQuery, Dictionary<string, JsonElement>>
{
    public Task<Dictionary<string, JsonElement>> Handle(AdminGetSettingsQuery request, CancellationToken cancellationToken) =>
        mediator.Send(new GetPublicSettingsQuery(), cancellationToken);
}

public record AdminPutSettingCommand(string Key, JsonElement Value) : IRequest<Unit>;

public class AdminPutSettingHandler(IApplicationDbContext db) : IRequestHandler<AdminPutSettingCommand, Unit>
{
    public async Task<Unit> Handle(AdminPutSettingCommand request, CancellationToken cancellationToken)
    {
        var json = request.Value.GetRawText();
        var row = await db.SiteSettings.FirstOrDefaultAsync(s => s.Key == request.Key, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            row = new SiteSetting { Key = request.Key };
            db.SiteSettings.Add(row);
        }

        row.ValueJson = json;
        row.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
