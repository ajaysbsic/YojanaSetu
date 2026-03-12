using Microsoft.EntityFrameworkCore;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Scheme> Schemes { get; }
    DbSet<SchemeSourceRecord> SchemeSourceRecords { get; }
    DbSet<User> Users { get; }
    DbSet<UserProfile> UserProfiles { get; }
    DbSet<UserFavorite> UserFavorites { get; }
    DbSet<UserDeviceToken> UserDeviceTokens { get; }
    DbSet<UserNotification> UserNotifications { get; }
    DbSet<SchemeView> SchemeViews { get; }
    DbSet<IngestionRunLog> IngestionRunLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
