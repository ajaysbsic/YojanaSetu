using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Notifications;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Services.Notifications;

public sealed class NotificationTriggerService : INotificationTriggerService
{
    private static readonly string[] SupportedDateFormats =
    [
        "dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "dd MMM yyyy", "d MMM yyyy"
    ];

    private readonly IApplicationDbContext _dbContext;

    public NotificationTriggerService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> TriggerAsync(string triggerType, CancellationToken cancellationToken = default)
    {
        var normalizedType = triggerType.Trim().ToLowerInvariant();

        return normalizedType switch
        {
            NotificationTriggerType.NewScheme => await TriggerNewSchemeAsync(cancellationToken),
            NotificationTriggerType.DeadlineNearing => await TriggerDeadlineNearingAsync(cancellationToken),
            NotificationTriggerType.StateRelease => await TriggerStateReleaseAsync(cancellationToken),
            _ => throw new InvalidOperationException($"Unsupported notification trigger type '{triggerType}'.")
        };
    }

    private async Task<int> TriggerNewSchemeAsync(CancellationToken cancellationToken)
    {
        var since = DateTime.UtcNow.AddDays(-1);

        var schemes = await _dbContext.Schemes
            .AsNoTracking()
            .Where(x => x.CreatedAt >= since)
            .OrderByDescending(x => x.CreatedAt)
            .Take(30)
            .ToListAsync(cancellationToken);

        return await CreateNotificationsForUsersAsync(
            NotificationTriggerType.NewScheme,
            schemes,
            (scheme, user) => ("New scheme added", $"{scheme.NameEnglish} is now available for applications."),
            stateFiltered: false,
            cancellationToken);
    }

    private async Task<int> TriggerDeadlineNearingAsync(CancellationToken cancellationToken)
    {
        var windowStart = DateTime.UtcNow.Date;
        var windowEnd = windowStart.AddDays(7);

        var schemes = await _dbContext.Schemes
            .AsNoTracking()
            .Where(x => x.ApplyUrl.Length > 0)
            .OrderByDescending(x => x.LastSyncedAt)
            .Take(120)
            .ToListAsync(cancellationToken);

        var candidates = schemes
            .Select(scheme => new
            {
                Scheme = scheme,
                Deadline = TryExtractDeadline(scheme)
            })
            .Where(x => x.Deadline.HasValue && x.Deadline.Value.Date >= windowStart && x.Deadline.Value.Date <= windowEnd)
            .Select(x => x.Scheme)
            .ToList();

        return await CreateNotificationsForUsersAsync(
            NotificationTriggerType.DeadlineNearing,
            candidates,
            (scheme, user) => ("Application deadline nearing", $"Apply soon for {scheme.NameEnglish}. Deadline appears to be approaching."),
            stateFiltered: false,
            cancellationToken);
    }

    private async Task<int> TriggerStateReleaseAsync(CancellationToken cancellationToken)
    {
        var since = DateTime.UtcNow.AddDays(-2);

        var schemes = await _dbContext.Schemes
            .AsNoTracking()
            .Where(x => x.CreatedAt >= since && !x.State.Equals("All"))
            .OrderByDescending(x => x.CreatedAt)
            .Take(60)
            .ToListAsync(cancellationToken);

        return await CreateNotificationsForUsersAsync(
            NotificationTriggerType.StateRelease,
            schemes,
            (scheme, user) => ("New state-specific scheme", $"{scheme.NameEnglish} is now available in {scheme.State}."),
            stateFiltered: true,
            cancellationToken);
    }

    private async Task<int> CreateNotificationsForUsersAsync(
        string type,
        IReadOnlyCollection<Scheme> schemes,
        Func<Scheme, User, (string Title, string Message)> messageFactory,
        bool stateFiltered,
        CancellationToken cancellationToken)
    {
        if (schemes.Count == 0)
        {
            return 0;
        }

        var activeUserIds = await _dbContext.UserDeviceTokens
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => x.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (activeUserIds.Count == 0)
        {
            return 0;
        }

        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(x => activeUserIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        if (users.Count == 0)
        {
            return 0;
        }

        var dayStart = DateTime.UtcNow.Date;
        var existingToday = await _dbContext.UserNotifications
            .AsNoTracking()
            .Where(x => x.Type == type && x.CreatedAt >= dayStart)
            .Select(x => new { x.UserId, x.SchemeId })
            .ToListAsync(cancellationToken);

        var existingSet = existingToday
            .Where(x => x.SchemeId.HasValue)
            .Select(x => (x.UserId, x.SchemeId!.Value))
            .ToHashSet();

        var created = 0;

        foreach (var scheme in schemes)
        {
            foreach (var user in users)
            {
                if (stateFiltered && !IsStateMatch(user.State, scheme.State))
                {
                    continue;
                }

                if (existingSet.Contains((user.Id, scheme.Id)))
                {
                    continue;
                }

                var (title, message) = messageFactory(scheme, user);

                _dbContext.UserNotifications.Add(new UserNotification
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    SchemeId = scheme.Id,
                    Type = type,
                    Title = title,
                    Message = message,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });

                existingSet.Add((user.Id, scheme.Id));
                created++;
            }
        }

        if (created > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return created;
    }

    private static bool IsStateMatch(string userState, string schemeState)
    {
        if (string.IsNullOrWhiteSpace(schemeState) || schemeState.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return schemeState.Contains(userState, StringComparison.OrdinalIgnoreCase)
            || userState.Contains(schemeState, StringComparison.OrdinalIgnoreCase);
    }

    private static DateTime? TryExtractDeadline(Scheme scheme)
    {
        var combined = string.Join(" ", new[]
        {
            scheme.DescriptionEnglish,
            scheme.BenefitsEnglish,
            scheme.EligibilityEnglish
        }.Where(x => !string.IsNullOrWhiteSpace(x)));

        if (string.IsNullOrWhiteSpace(combined))
        {
            return null;
        }

        var matches = Regex.Matches(combined, "\\b(\\d{1,2}[-/]\\d{1,2}[-/]\\d{4}|\\d{4}-\\d{2}-\\d{2}|\\d{1,2}\\s+[A-Za-z]{3}\\s+\\d{4})\\b");
        foreach (Match match in matches)
        {
            if (DateTime.TryParseExact(match.Value, SupportedDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                return parsed;
            }

            if (DateTime.TryParse(match.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                return parsed;
            }
        }

        return null;
    }
}