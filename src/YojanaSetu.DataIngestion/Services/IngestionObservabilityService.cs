using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Ingestion.Dtos;
using YojanaSetu.Domain.Entities;
using YojanaSetu.Persistence;

namespace YojanaSetu.DataIngestion.Services;

public sealed class IngestionObservabilityService
{
    private readonly ApplicationDbContext _dbContext;

    public IngestionObservabilityService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task RecordSuccessAsync(
        string source,
        string jobName,
        DateTime startedAt,
        IReadOnlyCollection<SchemeSourceDto> fetchedRows,
        SchemeUpsertStats stats,
        CancellationToken cancellationToken = default)
    {
        var schemaFingerprint = ComputeSchemaFingerprint(fetchedRows);
        var contentHash = ComputeContentHash(fetchedRows);

        var previous = await _dbContext.IngestionRunLogs
            .AsNoTracking()
            .Where(x => x.Source == source && x.IsSuccess)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        var schemaChanged = previous is not null
            && !string.Equals(previous.SchemaFingerprint, schemaFingerprint, StringComparison.Ordinal);

        var contentDriftDetected = previous is not null
            && !string.Equals(previous.ContentDiffSummary, contentHash, StringComparison.Ordinal)
            && previous.FetchedCount > 0;

        var log = new IngestionRunLog
        {
            Id = Guid.NewGuid(),
            Source = source,
            JobName = jobName,
            StartedAt = startedAt,
            CompletedAt = DateTime.UtcNow,
            IsSuccess = true,
            FetchedCount = stats.FetchedCount,
            InsertedCount = stats.InsertedCount,
            UpdatedCount = stats.UpdatedCount,
            UnchangedCount = stats.UnchangedCount,
            SchemaChanged = schemaChanged,
            SchemaFingerprint = schemaFingerprint,
            ContentDriftDetected = contentDriftDetected,
            ContentDiffSummary = contentHash,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.IngestionRunLogs.Add(log);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordFailureAsync(
        string source,
        string jobName,
        DateTime startedAt,
        string failureReason,
        CancellationToken cancellationToken = default)
    {
        _dbContext.IngestionRunLogs.Add(new IngestionRunLog
        {
            Id = Guid.NewGuid(),
            Source = source,
            JobName = jobName,
            StartedAt = startedAt,
            CompletedAt = DateTime.UtcNow,
            IsSuccess = false,
            FailureReason = failureReason,
            CreatedAt = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string ComputeSchemaFingerprint(IReadOnlyCollection<SchemeSourceDto> rows)
    {
        if (rows.Count == 0)
        {
            return "empty";
        }

        var total = rows.Count;
        var shape = new Dictionary<string, int>
        {
            [nameof(SchemeSourceDto.NameEnglish)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.NameEnglish)),
            [nameof(SchemeSourceDto.Description)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.Description)),
            [nameof(SchemeSourceDto.Eligibility)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.Eligibility)),
            [nameof(SchemeSourceDto.Benefits)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.Benefits)),
            [nameof(SchemeSourceDto.Category)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.Category)),
            [nameof(SchemeSourceDto.State)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.State)),
            [nameof(SchemeSourceDto.Ministry)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.Ministry)),
            [nameof(SchemeSourceDto.ApplyUrl)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.ApplyUrl)),
            [nameof(SchemeSourceDto.ExternalId)] = rows.Count(x => !string.IsNullOrWhiteSpace(x.ExternalId))
        };

        var normalized = string.Join('|', shape.OrderBy(x => x.Key).Select(x => $"{x.Key}:{Math.Round((double)x.Value / total, 3)}"));
        return ComputeHash(normalized);
    }

    private static string ComputeContentHash(IReadOnlyCollection<SchemeSourceDto> rows)
    {
        if (rows.Count == 0)
        {
            return "empty";
        }

        var sample = rows
            .OrderBy(x => x.NameEnglish)
            .Take(100)
            .Select(x => $"{x.NameEnglish}|{x.ApplyUrl}|{x.Category}|{x.State}");

        return ComputeHash(string.Join("\n", sample));
    }

    private static string ComputeHash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}