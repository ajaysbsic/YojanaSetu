using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using YojanaSetu.API.Contracts;
using YojanaSetu.Application.Features.Schemes.Dtos;
using YojanaSetu.Application.Features.Schemes.Commands.TrackSchemeView;
using YojanaSetu.Application.Features.Schemes.Queries.GetEligibleSchemes;
using YojanaSetu.Application.Features.Schemes.Queries.GetCategories;
using YojanaSetu.Application.Features.Schemes.Queries.GetSchemeById;
using YojanaSetu.Application.Features.Schemes.Queries.GetSchemesByCategory;
using YojanaSetu.Application.Features.Schemes.Queries.GetSchemes;
using YojanaSetu.Application.Features.Schemes.Queries.GetTrendingSchemes;
using YojanaSetu.Application.Features.Schemes.Queries.MatchSchemes;
using YojanaSetu.Application.Features.Schemes.Queries.SearchSchemes;
using YojanaSetu.Application.Services.Eligibility;
using YojanaSetu.Application.Services.ProfileExtraction;

namespace YojanaSetu.API.Endpoints;

public static class SchemesEndpoints
{
    public static IEndpointRouteBuilder MapSchemesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/schemes").WithTags("Schemes");

        group.MapGet("/", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var schemes = await sender.Send(new GetSchemesQuery(), cancellationToken);
            return Results.Ok(schemes);
        })
        .WithName("GetSchemes")
        .Produces<List<SchemeDto>>(StatusCodes.Status200OK);

        group.MapGet("/search", async ([FromQuery] string q, [FromQuery] int? take, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new SearchSchemesQuery
            {
                Query = q,
                Take = take is > 0 and <= 100 ? take.Value : 20
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("SearchSchemes")
        .Produces<List<SchemeDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/category/{category}", async ([FromRoute] string category, [FromQuery] int? take, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetSchemesByCategoryQuery
            {
                Category = category,
                Take = take is > 0 and <= 200 ? take.Value : 50
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("GetSchemesByCategory")
        .Produces<List<SchemeDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            if (id == Guid.Empty)
            {
                return Results.BadRequest(new { message = "Scheme id must be a valid GUID." });
            }

            await sender.Send(new TrackSchemeViewCommand { SchemeId = id }, cancellationToken);

            var scheme = await sender.Send(new GetSchemeByIdQuery { Id = id }, cancellationToken);

            return scheme is null
                ? Results.NotFound(new { message = "Scheme not found." })
                : Results.Ok(scheme);
        })
        .WithName("GetSchemeById")
        .Produces<SchemeDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/trending", async ([FromQuery] int? days, [FromQuery] int? take, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetTrendingSchemesQuery
            {
                Days = days is > 0 and <= 90 ? days.Value : 7,
                Take = take is > 0 and <= 50 ? take.Value : 10
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("GetTrendingSchemes")
        .Produces<List<TrendingSchemeDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/match", async ([FromBody] MatchSchemesRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new MatchSchemesQuery
            {
                Age = request.Age,
                Income = request.Income,
                Gender = request.Gender,
                Occupation = request.Occupation,
                Category = request.Category,
                State = request.State,
                IsFarmer = request.IsFarmer,
                IsStudent = request.IsStudent,
                IsDisabled = request.IsDisabled,
                IsBusinessOwner = request.IsBusinessOwner
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("MatchSchemes")
        .Produces<List<SchemeDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/eligible", async ([FromBody] EligibleSchemesRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetEligibleSchemesQuery
            {
                UserId = request.UserId,
                Age = request.Age,
                Income = request.Income,
                Gender = request.Gender,
                Occupation = request.Occupation,
                State = request.State,
                Category = request.Category,
                IsFarmer = request.IsFarmer,
                IsStudent = request.IsStudent,
                IsDisabled = request.IsDisabled,
                IsBusinessOwner = request.IsBusinessOwner
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("GetEligibleSchemes")
        .Produces<List<EligibleSchemeResult>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/eligible-text", async ([FromBody] EligibleSchemesTextRequest request, ISender sender, IProfileExtractionService profileExtractionService, CancellationToken cancellationToken) =>
        {
            var extracted = profileExtractionService.Extract(request.ProfileText);

            var result = await sender.Send(new GetEligibleSchemesQuery
            {
                UserId = request.UserId,
                Age = extracted.Age,
                Income = extracted.Income,
                Gender = extracted.Gender,
                Occupation = extracted.Occupation,
                State = extracted.State,
                Category = extracted.Category,
                IsFarmer = extracted.IsFarmer,
                IsStudent = extracted.IsStudent,
                IsDisabled = extracted.IsDisabled,
                IsBusinessOwner = extracted.IsBusinessOwner
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("GetEligibleSchemesFromText")
        .Produces<List<EligibleSchemeResult>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/official", async (
            [FromQuery] string? state,
            [FromQuery] string? category,
            [FromQuery] int? take,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
        {
            var logger = loggerFactory.CreateLogger("OfficialSchemesEndpoint");
            var maxItems = take is > 0 and <= 50 ? take.Value : 20;

            var schemes = await FetchOfficialSchemesAsync(
                httpClientFactory,
                configuration,
                logger,
                state,
                category,
                maxItems,
                cancellationToken);

            return Results.Ok(schemes);
        })
        .WithName("GetOfficialSchemes")
        .Produces<List<SchemeDto>>(StatusCodes.Status200OK);

        app.MapGet("/api/categories", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var categories = await sender.Send(new GetCategoriesQuery(), cancellationToken);
            return Results.Ok(categories);
        })
        .WithName("GetCategories")
        .WithTags("Schemes")
        .Produces<List<string>>(StatusCodes.Status200OK);

        return app;
    }

    private static async Task<List<SchemeDto>> FetchOfficialSchemesAsync(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger logger,
        string? state,
        string? category,
        int take,
        CancellationToken cancellationToken)
    {
        var officialSchemes = new List<SchemeDto>();
        var officialConfig = configuration.GetSection("OfficialSchemes");

        var dataGovApiKey = officialConfig["DataGovApiKey"];
        var dataGovResourceId = officialConfig["DataGovResourceId"];

        if (!string.IsNullOrWhiteSpace(dataGovApiKey) && !string.IsNullOrWhiteSpace(dataGovResourceId))
        {
            try
            {
                var dataGovSchemes = await FetchFromDataGovAsync(
                    httpClientFactory,
                    officialConfig,
                    dataGovApiKey,
                    dataGovResourceId,
                    take,
                    cancellationToken);

                officialSchemes.AddRange(dataGovSchemes);
                logger.LogInformation("Fetched {Count} schemes from data.gov.in", dataGovSchemes.Count);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Unable to fetch schemes from data.gov.in; falling back to MyScheme sitemap");
            }
        }

        if (officialSchemes.Count == 0)
        {
            try
            {
                var sitemapSchemes = await FetchFromMySchemeSitemapAsync(httpClientFactory, officialConfig, take, cancellationToken);
                officialSchemes.AddRange(sitemapSchemes);
                logger.LogInformation("Fetched {Count} schemes from MyScheme sitemap", sitemapSchemes.Count);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Unable to fetch schemes from MyScheme sitemap");
            }
        }

        var filtered = officialSchemes
            .Where(s => string.IsNullOrWhiteSpace(state)
                || state.Equals("All", StringComparison.OrdinalIgnoreCase)
                || s.State.Contains(state, StringComparison.OrdinalIgnoreCase))
            .Where(s => string.IsNullOrWhiteSpace(category)
                || category.Equals("All", StringComparison.OrdinalIgnoreCase)
                || s.Category.Contains(category, StringComparison.OrdinalIgnoreCase))
            .GroupBy(s => s.ApplyUrl, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .Take(take)
            .ToList();

        return filtered;
    }

    private static async Task<List<SchemeDto>> FetchFromDataGovAsync(
        IHttpClientFactory httpClientFactory,
        IConfigurationSection officialConfig,
        string apiKey,
        string resourceId,
        int take,
        CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient();
        var baseUrl = officialConfig["DataGovBaseUrl"] ?? "https://api.data.gov.in/resource";
        var endpoint = $"{baseUrl.TrimEnd('/')}/{resourceId}?api-key={Uri.EscapeDataString(apiKey)}&format=json&limit={take}";

        using var response = await client.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        if (!document.RootElement.TryGetProperty("records", out var records) || records.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var schemes = new List<SchemeDto>();
        foreach (var record in records.EnumerateArray())
        {
            if (record.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var name = GetJsonString(record, "scheme_name", "scheme", "title", "name");
            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            var description = GetJsonString(record, "description", "details", "summary")
                ?? "Official scheme listing from data.gov.in.";

            var benefits = GetJsonString(record, "benefits", "benefit")
                ?? "Check the official link for detailed benefits.";

            var applyUrl = GetJsonString(record, "url", "apply_url", "link")
                ?? "https://www.myscheme.gov.in";

            if (!Uri.TryCreate(applyUrl, UriKind.Absolute, out _))
            {
                applyUrl = "https://www.myscheme.gov.in";
            }

            schemes.Add(new SchemeDto
            {
                Id = Guid.NewGuid(),
                NameEnglish = name,
                NameHindi = null,
                DescriptionEnglish = description,
                DescriptionHindi = null,
                BenefitsEnglish = benefits,
                BenefitsHindi = null,
                MinAge = 0,
                MaxAge = 120,
                MinIncome = 0,
                MaxIncome = decimal.MaxValue,
                Gender = "Any",
                Category = GetJsonString(record, "category", "beneficiary_category") ?? "All",
                IsFarmer = false,
                IsStudent = false,
                IsDisabled = false,
                IsBusinessOwner = false,
                State = GetJsonString(record, "state", "state_name") ?? "All",
                ApplyUrl = applyUrl,
                CreatedAt = DateTime.UtcNow
            });
        }

        return schemes;
    }

    private static async Task<List<SchemeDto>> FetchFromMySchemeSitemapAsync(
        IHttpClientFactory httpClientFactory,
        IConfigurationSection officialConfig,
        int take,
        CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient();
        var sitemapUrl = officialConfig["MySchemeSitemapUrl"] ?? "https://www.myscheme.gov.in/sitemap.xml";

        var xml = await client.GetStringAsync(sitemapUrl, cancellationToken);
        var document = XDocument.Parse(xml);

        var urls = document
            .Descendants()
            .Where(element => element.Name.LocalName == "loc")
            .Select(element => element.Value.Trim())
            .Where(url => url.Contains("/schemes/", StringComparison.OrdinalIgnoreCase)
                || url.Contains("/scheme/", StringComparison.OrdinalIgnoreCase))
            .Take(take)
            .ToList();

        var schemes = new List<SchemeDto>(urls.Count);
        foreach (var url in urls)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                continue;
            }

            var slug = uri.Segments.LastOrDefault()?.Trim('/');
            var name = BuildTitleFromSlug(slug);

            schemes.Add(new SchemeDto
            {
                Id = Guid.NewGuid(),
                NameEnglish = name,
                NameHindi = null,
                DescriptionEnglish = "Official listing discovered from MyScheme portal.",
                DescriptionHindi = null,
                BenefitsEnglish = "Visit the official page to view eligibility and benefits.",
                BenefitsHindi = null,
                MinAge = 0,
                MaxAge = 120,
                MinIncome = 0,
                MaxIncome = decimal.MaxValue,
                Gender = "Any",
                Category = "All",
                IsFarmer = false,
                IsStudent = false,
                IsDisabled = false,
                IsBusinessOwner = false,
                State = "All",
                ApplyUrl = url,
                CreatedAt = DateTime.UtcNow
            });
        }

        return schemes;
    }

    private static string BuildTitleFromSlug(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return "Government Scheme";
        }

        var decoded = WebUtility.UrlDecode(slug)
            .Replace('-', ' ')
            .Trim();

        if (string.IsNullOrWhiteSpace(decoded))
        {
            return "Government Scheme";
        }

        var words = decoded
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => word.Length == 1
                ? word.ToUpperInvariant()
                : $"{char.ToUpperInvariant(word[0])}{word[1..]}");

        return string.Join(' ', words);
    }

    private static string? GetJsonString(JsonElement record, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (record.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
            {
                var text = value.GetString();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
            }
        }

        return null;
    }
}
