using YojanaSetu.DataIngestion.Crawlers;
using YojanaSetu.DataIngestion.Services;

namespace YojanaSetu.DataIngestion.Jobs;

public sealed class WeeklyIngestionJob
{
    private readonly MySchemeCrawler _crawler;
    private readonly SchemeDeduplicationService _dedupe;
    private readonly IngestionObservabilityService _observability;
    private readonly ILogger<WeeklyIngestionJob> _logger;

    public WeeklyIngestionJob(
        MySchemeCrawler crawler,
        SchemeDeduplicationService dedupe,
        IngestionObservabilityService observability,
        ILogger<WeeklyIngestionJob> logger)
    {
        _crawler = crawler;
        _dedupe = dedupe;
        _observability = observability;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        var startedAt = DateTime.UtcNow;
        _logger.LogInformation("Starting MyScheme weekly ingestion job");
        try
        {
            var sourceRows = await _crawler.CrawlAsync();
            var stats = await _dedupe.UpsertSchemesWithStatsAsync(sourceRows);

            await _observability.RecordSuccessAsync(
                source: _crawler.SourceName,
                jobName: nameof(WeeklyIngestionJob),
                startedAt: startedAt,
                fetchedRows: sourceRows,
                stats: stats);

            _logger.LogInformation(
                "Completed MyScheme ingestion. fetched={Fetched}, inserted={Inserted}, updated={Updated}, unchanged={Unchanged}",
                stats.FetchedCount,
                stats.InsertedCount,
                stats.UpdatedCount,
                stats.UnchangedCount);
        }
        catch (Exception ex)
        {
            await _observability.RecordFailureAsync(_crawler.SourceName, nameof(WeeklyIngestionJob), startedAt, ex.Message);
            _logger.LogError(ex, "MyScheme ingestion failed");
            throw;
        }
    }
}
