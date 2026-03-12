using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Persistence.Configurations;

public sealed class SchemeSourceRecordConfiguration : IEntityTypeConfiguration<SchemeSourceRecord>
{
    public void Configure(EntityTypeBuilder<SchemeSourceRecord> builder)
    {
        builder.ToTable("scheme_source_records");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Source).IsRequired().HasMaxLength(100);
        builder.Property(x => x.SourceUrl).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.SourceIdentifier).HasMaxLength(300);
        builder.Property(x => x.RawCategory).HasMaxLength(100);
        builder.Property(x => x.RawState).HasMaxLength(100);
        builder.Property(x => x.RawMinistry).HasMaxLength(200);

        builder.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(x => x.LastSyncedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(x => x.Source);
        builder.HasIndex(x => x.SchemeId);
        builder.HasIndex(x => new { x.Source, x.SourceUrl }).IsUnique();

        builder.HasOne(x => x.Scheme)
            .WithMany(x => x.SourceRecords)
            .HasForeignKey(x => x.SchemeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
