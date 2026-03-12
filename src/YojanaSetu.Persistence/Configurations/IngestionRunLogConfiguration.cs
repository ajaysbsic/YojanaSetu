using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Persistence.Configurations;

public sealed class IngestionRunLogConfiguration : IEntityTypeConfiguration<IngestionRunLog>
{
    public void Configure(EntityTypeBuilder<IngestionRunLog> builder)
    {
        builder.ToTable("ingestion_run_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Source).IsRequired().HasMaxLength(100);
        builder.Property(x => x.JobName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.SchemaFingerprint).HasMaxLength(2000);
        builder.Property(x => x.ContentDiffSummary).HasMaxLength(4000);
        builder.Property(x => x.FailureReason).HasMaxLength(2000);

        builder.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(x => new { x.Source, x.CreatedAt });
        builder.HasIndex(x => new { x.JobName, x.CreatedAt });
        builder.HasIndex(x => new { x.IsSuccess, x.CreatedAt });
    }
}