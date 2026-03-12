using System.Text.Json;
using YojanaSetu.DataIngestion.Parsers;

namespace YojanaSetu.DataIngestion.Crawlers;

public sealed class DataGovCrawler : SchemeCrawlerBase
{
    private readonly IConfiguration _configuration;
    private readonly JsonSchemeParser _jsonSchemeParser;

    public DataGovCrawler(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        JsonSchemeParser jsonSchemeParser,
        ILogger<DataGovCrawler> logger)
        : base(httpClientFactory, logger)
    {
        _configuration = configuration;
        _jsonSchemeParser = jsonSchemeParser;
    }

    public override string SourceName => "DataGov";
    public override string BaseUrl => "https://api.data.gov.in/resource";

    public override async Task<List<SchemeSourceDto>> CrawlAsync(CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["Ingestion:DataGov:ApiKey"];
        var datasetIds = _configuration.GetSection("Ingestion:DataGov:DatasetIds").Get<string[]>() ?? [];

        if (string.IsNullOrWhiteSpace(apiKey) || datasetIds.Length == 0)
        {
            Logger.LogWarning("[{Source}] Missing API key or dataset IDs. Skipping crawl.", SourceName);
            return [];
        }

        var client = HttpClientFactory.CreateClient("IngestionHttpClient");
        var schemes = new List<SchemeSourceDto>();

        foreach (var datasetId in datasetIds)
        {
            var endpoint = $"{BaseUrl.TrimEnd('/')}/{datasetId}?api-key={Uri.EscapeDataString(apiKey)}&format=json&limit=1000";
            Logger.LogInformation("[{Source}] Fetching dataset {DatasetId}", SourceName, datasetId);

            try
            {
                await using var stream = await client.GetStreamAsync(endpoint, cancellationToken);
                using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                var parsed = _jsonSchemeParser.ParseDataGovRecords(document, endpoint);
                foreach (var row in parsed)
                {
                    row.Source = SourceName;
                }

                schemes.AddRange(parsed);
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "[{Source}] Failed dataset ingestion for {DatasetId}", SourceName, datasetId);
            }

            await ThrottleAsync(cancellationToken);
        }

        return schemes;
    }
}
