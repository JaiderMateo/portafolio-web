using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

public class BlogPostConfiguration : IEntityTypeConfiguration<BlogPost>
{
    public void Configure(EntityTypeBuilder<BlogPost> b)
    {
        b.ToTable("blog_posts");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).HasMaxLength(500).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(520).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();
        b.Property(x => x.Excerpt).HasMaxLength(2000);
        b.Property(x => x.Content).HasColumnType("text");
        b.Property(x => x.Tags).HasColumnType("text[]");
        b.Property(x => x.CoverImageUrl).HasMaxLength(1000);
        b.HasIndex(x => new { x.Published, x.PublishedAt });
    }
}
