using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Persistence.Configurations;

public sealed class SchemeConfiguration : IEntityTypeConfiguration<Scheme>
{
    public void Configure(EntityTypeBuilder<Scheme> builder)
    {
        builder.ToTable("schemes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NameEnglish).IsRequired().HasMaxLength(300);
        builder.Property(x => x.NameHindi).HasMaxLength(300);
        builder.Property(x => x.DescriptionEnglish).IsRequired();
        builder.Property(x => x.DescriptionHindi);
        builder.Property(x => x.BenefitsEnglish).IsRequired();
        builder.Property(x => x.BenefitsHindi);
        builder.Property(x => x.EligibilityEnglish).IsRequired();
        builder.Property(x => x.EligibilityHindi);
        builder.Property(x => x.Ministry).IsRequired().HasMaxLength(200);

        builder.Property(x => x.Gender).IsRequired().HasMaxLength(30);
        builder.Property(x => x.Category).IsRequired().HasMaxLength(50);
        builder.Property(x => x.State).IsRequired().HasMaxLength(100);
        builder.Property(x => x.ApplyUrl).IsRequired().HasMaxLength(500);

        builder.Property(x => x.MinIncome).HasColumnType("numeric(18,2)");
        builder.Property(x => x.MaxIncome).HasColumnType("numeric(18,2)");

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.LastSyncedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(x => x.NameEnglish);
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.State);
        builder.HasIndex(x => x.Ministry);
        builder.HasIndex(x => new { x.State, x.Category, x.Gender });
    }
}
