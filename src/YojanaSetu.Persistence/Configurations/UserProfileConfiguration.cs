using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Persistence.Configurations;

public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("user_profiles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.Age)
            .IsRequired();

        builder.Property(x => x.Income)
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(x => x.Occupation)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Gender)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Category)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(x => x.UserId)
            .IsUnique();
    }
}
