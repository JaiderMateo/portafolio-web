using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
{
    public void Configure(EntityTypeBuilder<Experience> b)
    {
        b.ToTable("experiences");
        b.HasKey(x => x.Id);
        b.Property(x => x.Company).HasMaxLength(300).IsRequired();
        b.Property(x => x.Role).HasMaxLength(300).IsRequired();
        b.Property(x => x.Description).HasColumnType("text");
        b.Property(x => x.TechStack).HasColumnType("jsonb");
    }
}
