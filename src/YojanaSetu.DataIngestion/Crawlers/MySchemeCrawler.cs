using System.Xml.Linq;
using YojanaSetu.DataIngestion.Parsers;

namespace YojanaSetu.DataIngestion.Crawlers;

public sealed class MySchemeCrawler : SchemeCrawlerBase
{
    private static readonly string[] DisallowedPathFragments =
    [
        "/about",
        "/accessibility",
        "/contact",
        "/contingency",
        "/copyright",
        "/dashboard",
        "/disclaimer",
        "/faqs",
        "/hyperlink",
        "/monitoring",
        "/privacy",
        "/profile",
        "/screen-reader",
        "/security-policy",
        "/social-connect",
        "/team",
        "/terms",
        "/url-hosting",
        "/find-scheme",
        "/search"
    ];

    private static readonly string[] DisallowedTitleKeywords =
    [
        "about",
        "accessibility",
        "contact",
        "contingency",
        "copyright",
        "dashboard",
        "disclaimer",
        "frequently asked questions",
        "faq",
        "hyperlink",
        "monitoring",
        "privacy",
        "quick links",
        "reset form",
        "screen reader",
        "security policy",
        "social connect",
        "terms",
        "states/uts",
        "help us find the best schemes",
        "central schemes"
    ];

    private readonly HtmlSchemeParser _htmlSchemeParser;

    public MySchemeCrawler(
        IHttpClientFactory httpClientFactory,
        HtmlSchemeParser htmlSchemeParser,
        ILogger<MySchemeCrawler> logger)
        : base(httpClientFactory, logger)
    {
        _htmlSchemeParser = htmlSchemeParser;
    }

    public override string SourceName => "MyScheme";
    public override string BaseUrl => "https://www.myscheme.gov.in";

    public override async Task<List<SchemeSourceDto>> CrawlAsync(CancellationToken cancellationToken = default)
    {
        var client = HttpClientFactory.CreateClient("IngestionHttpClient");
        var listingCandidates = new[]
        {
            new Uri("https://www.myscheme.gov.in/schemes"),
            new Uri("https://www.myscheme.gov.in/search"),
            new Uri("https://www.myscheme.gov.in/"),
            new Uri("https://www.myscheme.gov.in/sitemap.xml")
        };

        var collectedLinks = new List<Uri>();
        foreach (var listingUri in listingCandidates)
        {
            try
            {
                Logger.LogInformation("[{Source}] Loading listing candidate {Url}", SourceName, listingUri);
                var payload = await client.GetStringAsync(listingUri, cancellationToken);

                var links = listingUri.AbsoluteUri.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)
                    ? await ExpandSitemapLinksAsync(client, listingUri, payload, cancellationToken)
                    : _htmlSchemeParser.ExtractSchemeLinks(payload, listingUri);

                collectedLinks.AddRange(links);
                if (collectedLinks.Count >= 200)
                {
                    break;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "[{Source}] Listing candidate failed {Url}", SourceName, listingUri);
            }
        }

        var schemeLinks = collectedLinks
            .DistinctBy(x => x.AbsoluteUri)
            .Where(IsLikelySchemeLink)
            .Take(200)
            .ToList();

        Logger.LogInformation("[{Source}] Found {Count} candidate scheme links", SourceName, schemeLinks.Count);

        var results = new List<SchemeSourceDto>(schemeLinks.Count);
        foreach (var link in schemeLinks)
        {
            try
            {
                var html = await client.GetStringAsync(link, cancellationToken);
                var parsed = _htmlSchemeParser.ParseSchemeDetails(html, link);
                parsed.Source = SourceName;
                parsed.SourceUrl = link.ToString();

                if (!IsLikelySchemeRecord(parsed))
                {
                    continue;
                }

                results.Add(parsed);
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "[{Source}] Failed parsing scheme page {Url}", SourceName, link);
            }

            await ThrottleAsync(cancellationToken);
        }

        return results;
    }

    private async Task<List<Uri>> ExpandSitemapLinksAsync(HttpClient client, Uri rootSitemapUri, string rootPayload, CancellationToken cancellationToken)
    {
        var discoveredSchemeLinks = new List<Uri>();
        var pendingSitemaps = new Queue<(Uri uri, string? payload)>();
        var visitedSitemaps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        pendingSitemaps.Enqueue((rootSitemapUri, rootPayload));

        while (pendingSitemaps.Count > 0 && discoveredSchemeLinks.Count < 400 && visitedSitemaps.Count < 25)
        {
            var (sitemapUri, payload) = pendingSitemaps.Dequeue();
            if (!visitedSitemaps.Add(sitemapUri.AbsoluteUri))
            {
                continue;
            }

            string xml;
            if (!string.IsNullOrWhiteSpace(payload))
            {
                xml = payload;
            }
            else
            {
                try
                {
                    xml = await client.GetStringAsync(sitemapUri, cancellationToken);
                }
                catch (Exception ex)
                {
                    Logger.LogWarning(ex, "[{Source}] Failed loading nested sitemap {Url}", SourceName, sitemapUri);
                    continue;
                }
            }

            var links = ExtractLinksFromSitemap(xml).ToList();

            foreach (var link in links)
            {
                if (link.AbsoluteUri.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                {
                    pendingSitemaps.Enqueue((link, null));
                }
                else
                {
                    discoveredSchemeLinks.Add(link);
                }

                if (discoveredSchemeLinks.Count >= 400)
                {
                    break;
                }
            }
        }

        return discoveredSchemeLinks
            .DistinctBy(x => x.AbsoluteUri)
            .ToList();
    }

    private static IEnumerable<Uri> ExtractLinksFromSitemap(string xml)
    {
        var xdoc = XDocument.Parse(xml);

        return xdoc
            .Descendants()
            .Where(x => string.Equals(x.Name.LocalName, "loc", StringComparison.OrdinalIgnoreCase))
            .Select(x => x.Value?.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => Uri.TryCreate(value, UriKind.Absolute, out var uri) ? uri : null)
            .Where(uri => uri is not null)
            .Select(uri => uri!)
            .Where(uri => uri.AbsoluteUri.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)
                || uri.AbsoluteUri.Contains("scheme", StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsLikelySchemeLink(Uri uri)
    {
        var path = uri.AbsolutePath.ToLowerInvariant();

        if (DisallowedPathFragments.Any(fragment => path.Contains(fragment, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        if (path == "/" || string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        return true;
    }

    private static bool IsLikelySchemeRecord(SchemeSourceDto scheme)
    {
        var title = scheme.NameEnglish?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title) || title.Length < 5)
        {
            return false;
        }

        var lowerTitle = title.ToLowerInvariant();
        if (DisallowedTitleKeywords.Any(keyword => lowerTitle.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        return true;
    }
}
