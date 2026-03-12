using YojanaSetu.DataIngestion.Parsers;

namespace YojanaSetu.DataIngestion.Crawlers;

public sealed class StateSchemeCrawler : SchemeCrawlerBase
{
    private readonly IConfiguration _configuration;
    private readonly HtmlSchemeParser _htmlSchemeParser;

    public StateSchemeCrawler(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        HtmlSchemeParser htmlSchemeParser,
        ILogger<StateSchemeCrawler> logger)
        : base(httpClientFactory, logger)
    {
        _configuration = configuration;
        _htmlSchemeParser = htmlSchemeParser;
    }

    public override string SourceName => "StatePortal";
    public override string BaseUrl => "https://www.india.gov.in";

    public override async Task<List<SchemeSourceDto>> CrawlAsync(CancellationToken cancellationToken = default)
    {
        var portals = _configuration.GetSection("Ingestion:States:PortalUrls").Get<string[]>() ?? [];
        if (portals.Length == 0)
        {
            Logger.LogInformation("[{Source}] No state portal URLs configured.", SourceName);
            return [];
        }

        var client = HttpClientFactory.CreateClient("IngestionHttpClient");
        var allResults = new List<SchemeSourceDto>();

        foreach (var portalUrl in portals)
        {
            if (!Uri.TryCreate(portalUrl, UriKind.Absolute, out var portalUri))
            {
                continue;
            }

            try
            {
                Logger.LogInformation("[{Source}] Crawling state portal {Portal}", SourceName, portalUri);
                var listingHtml = await client.GetStringAsync(portalUri, cancellationToken);
                var links = _htmlSchemeParser.ExtractSchemeLinks(listingHtml, portalUri).Take(100).ToList();

                foreach (var link in links)
                {
                    try
                    {
                        var html = await client.GetStringAsync(link, cancellationToken);
                        var parsed = _htmlSchemeParser.ParseSchemeDetails(html, link);
                        parsed.Source = SourceName;
                        parsed.SourceUrl = link.ToString();
                        allResults.Add(parsed);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWarning(ex, "[{Source}] Failed parsing state scheme page {Url}", SourceName, link);
                    }

                    await ThrottleAsync(cancellationToken);
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "[{Source}] Failed crawling portal {Portal}", SourceName, portalUri);
            }
        }

        return allResults;
    }
}
