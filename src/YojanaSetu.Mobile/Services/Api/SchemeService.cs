using System.Net.Http.Json;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using YojanaSetu.Mobile.Models.Api;

namespace YojanaSetu.Mobile.Services.Api;

public sealed class SchemeService : ISchemeService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly IApiBaseUrlResolver _baseUrlResolver;
    private readonly ILogger<SchemeService> _logger;

    public SchemeService(HttpClient httpClient, IApiBaseUrlResolver baseUrlResolver, ILogger<SchemeService> logger)
    {
        _httpClient = httpClient;
        _baseUrlResolver = baseUrlResolver;
        _logger = logger;
        _httpClient.Timeout = TimeSpan.FromSeconds(20);
    }

    public async Task<IReadOnlyList<SchemeDto>> GetSchemesAsync(CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), "/api/schemes");

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<SchemeDto>>(SerializerOptions, cancellationToken);
        return data ?? [];
    }

    public async Task<IReadOnlyList<SchemeDto>> MatchSchemesAsync(MatchSchemesRequest request, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), "/api/schemes/match");

        _logger.LogInformation("Calling API {Endpoint} for scheme matching", endpoint);
        Debug.WriteLine($"[YojanaSetu] POST {endpoint}");

        using var response = await _httpClient.PostAsJsonAsync(endpoint, request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<SchemeDto>>(SerializerOptions, cancellationToken);
        _logger.LogInformation("Received {Count} matched schemes from {Endpoint}", data?.Count ?? 0, endpoint);
        return data ?? [];
    }

    public async Task<IReadOnlyList<EligibleSchemeResultDto>> GetEligibleSchemesAsync(MatchSchemesRequest request, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), "/api/schemes/eligible");

        _logger.LogInformation("Calling API {Endpoint} for scored eligibility", endpoint);

        using var response = await _httpClient.PostAsJsonAsync(endpoint, request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<EligibleSchemeResultDto>>(SerializerOptions, cancellationToken);
        return data ?? [];
    }

    public async Task<IReadOnlyList<SchemeDto>> GetOfficialSchemesAsync(MatchSchemesRequest request, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = BuildOfficialSchemesEndpoint(baseUrl, request);

        _logger.LogInformation("Calling API {Endpoint} for official scheme fallback", endpoint);
        Debug.WriteLine($"[YojanaSetu] GET {endpoint}");

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<SchemeDto>>(SerializerOptions, cancellationToken);
        _logger.LogInformation("Received {Count} official schemes from {Endpoint}", data?.Count ?? 0, endpoint);
        return data ?? [];
    }

    public async Task<SchemeDto?> GetSchemeDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), $"/api/schemes/{id}");

        _logger.LogInformation("Calling API {Endpoint} for scheme details", endpoint);
        Debug.WriteLine($"[YojanaSetu] GET {endpoint}");

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<SchemeDto>(SerializerOptions, cancellationToken);
    }

    public async Task<IReadOnlyList<SchemeDto>> SearchSchemesAsync(string query, int take = 20, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), $"/api/schemes/search?q={Uri.EscapeDataString(query)}&take={take}");

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<SchemeDto>>(SerializerOptions, cancellationToken);
        return data ?? [];
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), "/api/categories");

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<string>>(SerializerOptions, cancellationToken);
        return data ?? [];
    }

    public async Task<IReadOnlyList<SchemeDto>> GetSchemesByCategoryAsync(string category, int take = 50, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), $"/api/schemes/category/{Uri.EscapeDataString(category)}?take={take}");

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<SchemeDto>>(SerializerOptions, cancellationToken);
        return data ?? [];
    }

    public async Task<IReadOnlyList<TrendingSchemeDto>> GetTrendingSchemesAsync(int days = 7, int take = 10, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), $"/api/schemes/trending?days={days}&take={take}");

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<TrendingSchemeDto>>(SerializerOptions, cancellationToken);
        return data ?? [];
    }

    public async Task RegisterDeviceTokenAsync(RegisterDeviceTokenRequest request, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), "/api/notifications/device-token");

        using var response = await _httpClient.PostAsJsonAsync(endpoint, request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task AddFavoriteAsync(FavoriteRequest request, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), "/api/favorite");

        using var response = await _httpClient.PostAsJsonAsync(endpoint, request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveFavoriteAsync(Guid userId, Guid schemeId, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), $"/api/favorite/{schemeId}?userId={userId}");

        using var response = await _httpClient.DeleteAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<IReadOnlyList<FavoriteSchemeDto>> GetFavoritesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var baseUrl = await _baseUrlResolver.ResolveBaseUrlAsync();
        var endpoint = new Uri(new Uri(baseUrl), $"/api/favorites?userId={userId}");

        using var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<FavoriteSchemeDto>>(SerializerOptions, cancellationToken);
        return data ?? [];
    }

    private static Uri BuildOfficialSchemesEndpoint(string baseUrl, MatchSchemesRequest request)
    {
        var state = Uri.EscapeDataString(request.State ?? "All");
        var category = Uri.EscapeDataString(request.Category ?? "All");
        var endpoint = $"/api/schemes/official?state={state}&category={category}&take=20";
        return new Uri(new Uri(baseUrl), endpoint);
    }
}
