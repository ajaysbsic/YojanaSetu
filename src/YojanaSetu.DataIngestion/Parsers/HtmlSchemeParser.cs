using HtmlAgilityPack;

namespace YojanaSetu.DataIngestion.Parsers;

public sealed class HtmlSchemeParser
{
    public SchemeSourceDto ParseSchemeDetails(string html, Uri sourceUri)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        string ExtractByXPath(params string[] xpaths)
        {
            foreach (var xpath in xpaths)
            {
                var node = doc.DocumentNode.SelectSingleNode(xpath);
                var text = node?.InnerText?.Trim();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return HtmlEntity.DeEntitize(text);
                }
            }

            return string.Empty;
        }

        var scheme = new SchemeSourceDto
        {
            NameEnglish = ExtractByXPath("//h1", "//h2", "//meta[@property='og:title']/@content"),
            Description = ExtractByXPath("//section[contains(@class,'description')]", "//div[contains(@class,'description')]", "//p"),
            Eligibility = ExtractByXPath("//section[contains(.,'Eligibility')]", "//div[contains(.,'Eligibility')]") ,
            Benefits = ExtractByXPath("//section[contains(.,'Benefits')]", "//div[contains(.,'Benefits')]") ,
            Category = ExtractByXPath("//span[contains(@class,'category')]"),
            Ministry = ExtractByXPath("//span[contains(@class,'ministry')]", "//div[contains(.,'Ministry')]") ,
            SourceUrl = sourceUri.ToString(),
            ApplyUrl = ExtractApplyUrl(doc, sourceUri),
            Source = "MyScheme",
            IsVerified = true
        };

        scheme.State = "All";

        if (string.IsNullOrWhiteSpace(scheme.ApplyUrl))
        {
            scheme.ApplyUrl = sourceUri.ToString();
        }

        return scheme;
    }

    public List<Uri> ExtractSchemeLinks(string listingHtml, Uri baseUri)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(listingHtml);

        var links = doc.DocumentNode
            .SelectNodes("//a[@href]")?
            .Select(node => node.GetAttributeValue("href", string.Empty).Trim())
            .Where(href => !string.IsNullOrWhiteSpace(href))
            .Select(href => Uri.TryCreate(baseUri, href, out var uri) ? uri : null)
            .Where(uri => uri is not null)
            .Select(uri => uri!)
            .Where(uri => uri.AbsoluteUri.Contains("/schemes/", StringComparison.OrdinalIgnoreCase)
                || uri.AbsoluteUri.Contains("/scheme/", StringComparison.OrdinalIgnoreCase))
            .DistinctBy(uri => uri.AbsoluteUri)
            .ToList() ?? [];

        return links;
    }

    private static string ExtractApplyUrl(HtmlDocument doc, Uri sourceUri)
    {
        var candidate = doc.DocumentNode
            .SelectNodes("//a[@href]")?
            .Select(a => a.GetAttributeValue("href", string.Empty).Trim())
            .FirstOrDefault(href => href.Contains("apply", StringComparison.OrdinalIgnoreCase)
                || href.Contains("registration", StringComparison.OrdinalIgnoreCase));

        if (string.IsNullOrWhiteSpace(candidate))
        {
            return sourceUri.ToString();
        }

        return Uri.TryCreate(sourceUri, candidate, out var fullUri)
            ? fullUri.ToString()
            : sourceUri.ToString();
    }
}
