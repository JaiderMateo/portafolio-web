using Microsoft.EntityFrameworkCore;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Project> Projects { get; }
    DbSet<Skill> Skills { get; }
    DbSet<Experience> Experiences { get; }
    DbSet<BlogPost> BlogPosts { get; }
    DbSet<Testimonial> Testimonials { get; }
    DbSet<ContactMessage> ContactMessages { get; }
    DbSet<AdminUser> AdminUsers { get; }
    DbSet<SiteSetting> SiteSettings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
