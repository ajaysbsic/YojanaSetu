namespace YojanaSetu.DataIngestion.Crawlers;

public abstract class SchemeCrawlerBase
{
    protected readonly IHttpClientFactory HttpClientFactory;
    protected readonly ILogger Logger;

    protected SchemeCrawlerBase(IHttpClientFactory httpClientFactory, ILogger logger)
    {
        HttpClientFactory = httpClientFactory;
        Logger = logger;
    }

    public abstract string SourceName { get; }
    public abstract string BaseUrl { get; }

    public abstract Task<List<SchemeSourceDto>> CrawlAsync(CancellationToken cancellationToken = default);

    protected static async Task ThrottleAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
    }
}
