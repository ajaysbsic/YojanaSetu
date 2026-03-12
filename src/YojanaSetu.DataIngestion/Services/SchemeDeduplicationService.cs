using Microsoft.EntityFrameworkCore;
using YojanaSetu.Domain.Entities;
using YojanaSetu.Persistence;

namespace YojanaSetu.DataIngestion.Services;

public sealed class SchemeDeduplicationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly SchemeNormalizationService _normalizationService;
    private readonly ILogger<SchemeDeduplicationService> _logger;

    public SchemeDeduplicationService(
        ApplicationDbContext dbContext,
        SchemeNormalizationService normalizationService,
        ILogger<SchemeDeduplicationService> logger)
    {
        _dbContext = dbContext;
        _normalizationService = normalizationService;
        _logger = logger;
    }

    public async Task<int> UpsertSchemesAsync(IEnumerable<SchemeSourceDto> sourceSchemes, CancellationToken cancellationToken = default)
    {
        var stats = await UpsertSchemesWithStatsAsync(sourceSchemes, cancellationToken);
        return stats.InsertedCount + stats.UpdatedCount + stats.UnchangedCount;
    }

    public async Task<SchemeUpsertStats> UpsertSchemesWithStatsAsync(IEnumerable<SchemeSourceDto> sourceSchemes, CancellationToken cancellationToken = default)
    {
        var fetchedCount = 0;
        var insertedCount = 0;
        var updatedCount = 0;
        var unchangedCount = 0;

        foreach (var source in sourceSchemes)
        {
            fetchedCount++;

            if (string.IsNullOrWhiteSpace(source.NameEnglish))
            {
                continue;
            }

            var normalized = _normalizationService.Normalize(source);
            var match = await FindBestDuplicateAsync(normalized.NameEnglish, normalized.ApplyUrl, cancellationToken);

            if (match is null)
            {
                normalized.Id = Guid.NewGuid();
                normalized.SourceRecords.Add(_normalizationService.NormalizeSourceRecord(source, normalized.Id));
                _dbContext.Schemes.Add(normalized);
                insertedCount++;
                continue;
            }

            var hasMeaningfulChanges = HasMeaningfulChanges(match, normalized);
            ApplyUpdates(match, normalized);
            await UpsertSourceRecordAsync(match.Id, source, cancellationToken);
            if (hasMeaningfulChanges)
            {
                updatedCount++;
            }
            else
            {
                unchangedCount++;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new SchemeUpsertStats
        {
            FetchedCount = fetchedCount,
            InsertedCount = insertedCount,
            UpdatedCount = updatedCount,
            UnchangedCount = unchangedCount
        };
    }

    private async Task<Scheme?> FindBestDuplicateAsync(string nameEnglish, string applyUrl, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(applyUrl))
        {
            var exactByUrl = await _dbContext.Schemes.FirstOrDefaultAsync(
                x => x.ApplyUrl == applyUrl,
                cancellationToken);

            if (exactByUrl is not null)
            {
                return exactByUrl;
            }
        }

        var candidates = await _dbContext.Schemes
            .Where(x => x.NameEnglish.Length > 0)
            .OrderByDescending(x => x.LastSyncedAt)
            .Take(500)
            .ToListAsync(cancellationToken);

        var best = candidates
            .Select(x => new
            {
                Scheme = x,
                Similarity = GetSimilarityPercent(x.NameEnglish, nameEnglish)
            })
            .OrderByDescending(x => x.Similarity)
            .FirstOrDefault();

        return best is { Similarity: >= 90 } ? best.Scheme : null;
    }

    private async Task UpsertSourceRecordAsync(Guid schemeId, SchemeSourceDto source, CancellationToken cancellationToken)
    {
        var sourceUrl = string.IsNullOrWhiteSpace(source.SourceUrl) ? source.ApplyUrl : source.SourceUrl;

        var existing = await _dbContext.SchemeSourceRecords.FirstOrDefaultAsync(
            x => x.SchemeId == schemeId && x.Source == source.Source && x.SourceUrl == sourceUrl,
            cancellationToken);

        if (existing is null)
        {
            _dbContext.SchemeSourceRecords.Add(_normalizationService.NormalizeSourceRecord(source, schemeId));
            return;
        }

        var normalized = _normalizationService.NormalizeSourceRecord(source, schemeId);
        existing.SourceIdentifier = normalized.SourceIdentifier;
        existing.RawCategory = normalized.RawCategory;
        existing.RawState = normalized.RawState;
        existing.RawMinistry = normalized.RawMinistry;
        existing.LastSyncedAt = normalized.LastSyncedAt;
        existing.IsVerified = normalized.IsVerified;
    }

    private static void ApplyUpdates(Scheme target, Scheme incoming)
    {
        target.NameEnglish = incoming.NameEnglish;
        target.NameHindi = incoming.NameHindi;
        target.DescriptionEnglish = incoming.DescriptionEnglish;
        target.DescriptionHindi = incoming.DescriptionHindi;
        target.BenefitsEnglish = incoming.BenefitsEnglish;
        target.BenefitsHindi = incoming.BenefitsHindi;
        target.EligibilityEnglish = incoming.EligibilityEnglish;
        target.EligibilityHindi = incoming.EligibilityHindi;
        target.Ministry = incoming.Ministry;
        target.Category = incoming.Category;
        target.State = incoming.State;
        target.ApplyUrl = incoming.ApplyUrl;
        target.LastSyncedAt = DateTime.UtcNow;
    }

    private static bool HasMeaningfulChanges(Scheme current, Scheme incoming)
    {
        return !string.Equals(current.NameEnglish, incoming.NameEnglish, StringComparison.Ordinal)
            || !string.Equals(current.DescriptionEnglish, incoming.DescriptionEnglish, StringComparison.Ordinal)
            || !string.Equals(current.BenefitsEnglish, incoming.BenefitsEnglish, StringComparison.Ordinal)
            || !string.Equals(current.EligibilityEnglish, incoming.EligibilityEnglish, StringComparison.Ordinal)
            || !string.Equals(current.Ministry, incoming.Ministry, StringComparison.Ordinal)
            || !string.Equals(current.Category, incoming.Category, StringComparison.Ordinal)
            || !string.Equals(current.State, incoming.State, StringComparison.Ordinal)
            || !string.Equals(current.ApplyUrl, incoming.ApplyUrl, StringComparison.Ordinal);
    }

    private static int GetSimilarityPercent(string left, string right)
    {
        if (string.Equals(left, right, StringComparison.OrdinalIgnoreCase))
        {
            return 100;
        }

        var distance = LevenshteinDistance(
            left.Trim().ToLowerInvariant(),
            right.Trim().ToLowerInvariant());

        var maxLength = Math.Max(left.Length, right.Length);
        if (maxLength == 0)
        {
            return 100;
        }

        var similarity = 1.0 - (double)distance / maxLength;
        return (int)Math.Round(similarity * 100, MidpointRounding.AwayFromZero);
    }

    private static int LevenshteinDistance(string source, string target)
    {
        if (source.Length == 0)
        {
            return target.Length;
        }

        if (target.Length == 0)
        {
            return source.Length;
        }

        var matrix = new int[source.Length + 1, target.Length + 1];

        for (var i = 0; i <= source.Length; i++)
        {
            matrix[i, 0] = i;
        }

        for (var j = 0; j <= target.Length; j++)
        {
            matrix[0, j] = j;
        }

        for (var i = 1; i <= source.Length; i++)
        {
            for (var j = 1; j <= target.Length; j++)
            {
                var cost = source[i - 1] == target[j - 1] ? 0 : 1;
                matrix[i, j] = Math.Min(
                    Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                    matrix[i - 1, j - 1] + cost);
            }
        }

        return matrix[source.Length, target.Length];
    }
}
