using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Persistence.Configurations;

public sealed class SchemeViewConfiguration : IEntityTypeConfiguration<SchemeView>
{
    public void Configure(EntityTypeBuilder<SchemeView> builder)
    {
        builder.ToTable("scheme_views");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SchemeId)
            .IsRequired();

        builder.Property(x => x.Date)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Count)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(x => x.SchemeId);
        builder.HasIndex(x => x.Date);
        builder.HasIndex(x => new { x.SchemeId, x.Date }).IsUnique();

        builder.HasOne(x => x.Scheme)
            .WithMany(x => x.Views)
            .HasForeignKey(x => x.SchemeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
