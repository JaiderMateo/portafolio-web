using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> b)
    {
        b.ToTable("projects");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).HasMaxLength(300).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(320).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.LongDescription).HasColumnType("text");
        b.Property(x => x.TechStack).HasColumnType("jsonb");
        b.Property(x => x.GitHubUrl).HasMaxLength(500);
        b.Property(x => x.DemoUrl).HasMaxLength(500);
        b.Property(x => x.ImageUrl).HasMaxLength(1000);
        b.Property(x => x.CreatedAt).HasDefaultValueSql("now() at time zone 'utc'");
    }
}
