using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Persistence;

public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Scheme> Schemes => Set<Scheme>();
    public DbSet<SchemeSourceRecord> SchemeSourceRecords => Set<SchemeSourceRecord>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();
    public DbSet<UserDeviceToken> UserDeviceTokens => Set<UserDeviceToken>();
    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();
    public DbSet<SchemeView> SchemeViews => Set<SchemeView>();
    public DbSet<IngestionRunLog> IngestionRunLogs => Set<IngestionRunLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
