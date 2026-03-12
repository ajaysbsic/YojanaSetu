using SQLite;
using YojanaSetu.Mobile.Models.Api;
using YojanaSetu.Mobile.Models.Cache;

namespace YojanaSetu.Mobile.Data.Cache;

public sealed class SchemeCacheRepository : ISchemeCacheRepository
{
    private readonly SQLiteAsyncConnection _database;

    public SchemeCacheRepository()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, CacheConstants.DatabaseName);
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<CachedScheme>().Wait();
        _database.CreateTableAsync<CachedEligibilityScheme>().Wait();
        _database.CreateTableAsync<CachedCategory>().Wait();
        _database.CreateTableAsync<CachedTrendingScheme>().Wait();
    }

    public async Task SaveMatchedSchemesAsync(IEnumerable<SchemeDto> schemes)
    {
        var existing = await _database.Table<CachedScheme>().ToListAsync();
        var bookmarkMap = existing.ToDictionary(x => x.SchemeId, x => x.IsBookmarked);

        foreach (var scheme in schemes)
        {
            var row = new CachedScheme
            {
                SchemeId = scheme.Id,
                CachedAtUtc = DateTime.UtcNow,
                NameEnglish = scheme.NameEnglish,
                NameHindi = scheme.NameHindi,
                DescriptionEnglish = scheme.DescriptionEnglish,
                DescriptionHindi = scheme.DescriptionHindi,
                BenefitsEnglish = scheme.BenefitsEnglish,
                BenefitsHindi = scheme.BenefitsHindi,
                ApplyUrl = scheme.ApplyUrl,
                LastSyncedAt = scheme.LastSyncedAt == default ? DateTime.UtcNow : scheme.LastSyncedAt,
                IsBookmarked = bookmarkMap.GetValueOrDefault(scheme.Id)
            };

            await _database.InsertOrReplaceAsync(row);
        }
    }

    public async Task<IReadOnlyList<SchemeDto>> GetCachedMatchedSchemesAsync()
    {
        var rows = await _database.Table<CachedScheme>()
            .OrderByDescending(x => x.CachedAtUtc)
            .ToListAsync();

        return rows.Select(x => new SchemeDto
            {
                Id = x.SchemeId,
                NameEnglish = x.NameEnglish,
                NameHindi = x.NameHindi,
                DescriptionEnglish = x.DescriptionEnglish,
                DescriptionHindi = x.DescriptionHindi,
                BenefitsEnglish = x.BenefitsEnglish,
                BenefitsHindi = x.BenefitsHindi,
                ApplyUrl = x.ApplyUrl,
                CreatedAt = x.CachedAtUtc,
                LastSyncedAt = x.LastSyncedAt == default ? x.CachedAtUtc : x.LastSyncedAt
            })
            .ToList();
    }

    public async Task SaveLastEligibilityResultsAsync(IEnumerable<SchemeDto> schemes, IReadOnlyDictionary<Guid, int>? matchScores = null)
    {
        await _database.DeleteAllAsync<CachedEligibilityScheme>();

        foreach (var scheme in schemes)
        {
            var row = new CachedEligibilityScheme
            {
                SchemeId = scheme.Id,
                CachedAtUtc = DateTime.UtcNow,
                NameEnglish = scheme.NameEnglish,
                NameHindi = scheme.NameHindi,
                DescriptionEnglish = scheme.DescriptionEnglish,
                DescriptionHindi = scheme.DescriptionHindi,
                BenefitsEnglish = scheme.BenefitsEnglish,
                BenefitsHindi = scheme.BenefitsHindi,
                ApplyUrl = scheme.ApplyUrl,
                LastSyncedAt = scheme.LastSyncedAt == default ? DateTime.UtcNow : scheme.LastSyncedAt,
                MatchScore = matchScores is not null && matchScores.TryGetValue(scheme.Id, out var score) ? score : 0
            };

            await _database.InsertOrReplaceAsync(row);
        }
    }

    public async Task<CachedEligibilityResults> GetLastEligibilityResultsAsync()
    {
        var rows = await _database.Table<CachedEligibilityScheme>()
            .OrderByDescending(x => x.MatchScore)
            .ToListAsync();

        var schemes = rows.Select(ToSchemeDto).ToList();
        var scores = rows.ToDictionary(x => x.SchemeId, x => x.MatchScore);

        return new CachedEligibilityResults
        {
            Schemes = schemes,
            MatchScores = scores
        };
    }

    public async Task SaveCategoriesAsync(IEnumerable<string> categories)
    {
        await _database.DeleteAllAsync<CachedCategory>();

        foreach (var category in categories.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            await _database.InsertOrReplaceAsync(new CachedCategory
            {
                Name = category,
                CachedAtUtc = DateTime.UtcNow
            });
        }
    }

    public async Task<IReadOnlyList<string>> GetCachedCategoriesAsync()
    {
        var rows = await _database.Table<CachedCategory>()
            .OrderBy(x => x.Name)
            .ToListAsync();

        return rows.Select(x => x.Name).ToList();
    }

    public async Task SaveTrendingSchemesAsync(IEnumerable<TrendingSchemeDto> schemes)
    {
        await _database.DeleteAllAsync<CachedTrendingScheme>();

        foreach (var scheme in schemes)
        {
            await _database.InsertOrReplaceAsync(new CachedTrendingScheme
            {
                SchemeId = scheme.SchemeId,
                CachedAtUtc = DateTime.UtcNow,
                SchemeName = scheme.SchemeName,
                Category = scheme.Category,
                State = scheme.State,
                ApplyUrl = scheme.ApplyUrl,
                Views = scheme.Views
            });
        }
    }

    public async Task<IReadOnlyList<TrendingSchemeDto>> GetCachedTrendingSchemesAsync()
    {
        var rows = await _database.Table<CachedTrendingScheme>()
            .OrderByDescending(x => x.Views)
            .ToListAsync();

        return rows.Select(x => new TrendingSchemeDto
        {
            SchemeId = x.SchemeId,
            SchemeName = x.SchemeName,
            Category = x.Category,
            State = x.State,
            ApplyUrl = x.ApplyUrl,
            Views = x.Views
        }).ToList();
    }

    public async Task SaveTopSchemesAsync(IEnumerable<SchemeDto> schemes)
    {
        await SaveMatchedSchemesAsync(schemes);
    }

    public async Task<IReadOnlyList<SchemeDto>> GetCachedTopSchemesAsync()
    {
        return await GetCachedMatchedSchemesAsync();
    }

    public async Task<IReadOnlyList<SchemeDto>> GetBookmarkedSchemesAsync()
    {
        var rows = await _database.Table<CachedScheme>()
            .Where(x => x.IsBookmarked)
            .OrderByDescending(x => x.CachedAtUtc)
            .ToListAsync();

        return rows.Select(x => new SchemeDto
            {
                Id = x.SchemeId,
                NameEnglish = x.NameEnglish,
                NameHindi = x.NameHindi,
                DescriptionEnglish = x.DescriptionEnglish,
                DescriptionHindi = x.DescriptionHindi,
                BenefitsEnglish = x.BenefitsEnglish,
                BenefitsHindi = x.BenefitsHindi,
                ApplyUrl = x.ApplyUrl,
                CreatedAt = x.CachedAtUtc,
                LastSyncedAt = x.LastSyncedAt == default ? x.CachedAtUtc : x.LastSyncedAt
            })
            .ToList();
    }

    public async Task<SchemeDto?> GetCachedSchemeByIdAsync(Guid schemeId)
    {
        var row = await _database.FindAsync<CachedScheme>(schemeId);
        if (row is null)
        {
            return null;
        }

        return new SchemeDto
        {
            Id = row.SchemeId,
            NameEnglish = row.NameEnglish,
            NameHindi = row.NameHindi,
            DescriptionEnglish = row.DescriptionEnglish,
            DescriptionHindi = row.DescriptionHindi,
            BenefitsEnglish = row.BenefitsEnglish,
            BenefitsHindi = row.BenefitsHindi,
            ApplyUrl = row.ApplyUrl,
            CreatedAt = row.CachedAtUtc,
            LastSyncedAt = row.LastSyncedAt == default ? row.CachedAtUtc : row.LastSyncedAt
        };
    }

    public async Task ToggleBookmarkAsync(Guid schemeId)
    {
        var row = await _database.FindAsync<CachedScheme>(schemeId);
        if (row is null)
        {
            return;
        }

        row.IsBookmarked = !row.IsBookmarked;
        row.CachedAtUtc = DateTime.UtcNow;
        await _database.InsertOrReplaceAsync(row);
    }

    public async Task<HashSet<Guid>> GetBookmarkedIdsAsync()
    {
        var rows = await _database.Table<CachedScheme>()
            .Where(x => x.IsBookmarked)
            .ToListAsync();

        return rows.Select(x => x.SchemeId).ToHashSet();
    }

    private static SchemeDto ToSchemeDto(CachedScheme row)
    {
        return new SchemeDto
        {
            Id = row.SchemeId,
            NameEnglish = row.NameEnglish,
            NameHindi = row.NameHindi,
            DescriptionEnglish = row.DescriptionEnglish,
            DescriptionHindi = row.DescriptionHindi,
            BenefitsEnglish = row.BenefitsEnglish,
            BenefitsHindi = row.BenefitsHindi,
            ApplyUrl = row.ApplyUrl,
            CreatedAt = row.CachedAtUtc,
            LastSyncedAt = row.LastSyncedAt == default ? row.CachedAtUtc : row.LastSyncedAt
        };
    }

    private static SchemeDto ToSchemeDto(CachedEligibilityScheme row)
    {
        return new SchemeDto
        {
            Id = row.SchemeId,
            NameEnglish = row.NameEnglish,
            NameHindi = row.NameHindi,
            DescriptionEnglish = row.DescriptionEnglish,
            DescriptionHindi = row.DescriptionHindi,
            BenefitsEnglish = row.BenefitsEnglish,
            BenefitsHindi = row.BenefitsHindi,
            ApplyUrl = row.ApplyUrl,
            CreatedAt = row.CachedAtUtc,
            LastSyncedAt = row.LastSyncedAt == default ? row.CachedAtUtc : row.LastSyncedAt
        };
    }
}
