using YojanaSetu.Mobile.Models.Api;

namespace YojanaSetu.Mobile.Services.Api;

public interface ISchemeService
{
    Task<IReadOnlyList<SchemeDto>> GetSchemesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SchemeDto>> MatchSchemesAsync(MatchSchemesRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EligibleSchemeResultDto>> GetEligibleSchemesAsync(MatchSchemesRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SchemeDto>> GetOfficialSchemesAsync(MatchSchemesRequest request, CancellationToken cancellationToken = default);
    Task<SchemeDto?> GetSchemeDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SchemeDto>> SearchSchemesAsync(string query, int take = 20, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SchemeDto>> GetSchemesByCategoryAsync(string category, int take = 50, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TrendingSchemeDto>> GetTrendingSchemesAsync(int days = 7, int take = 10, CancellationToken cancellationToken = default);
    Task RegisterDeviceTokenAsync(RegisterDeviceTokenRequest request, CancellationToken cancellationToken = default);
    Task AddFavoriteAsync(FavoriteRequest request, CancellationToken cancellationToken = default);
    Task RemoveFavoriteAsync(Guid userId, Guid schemeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FavoriteSchemeDto>> GetFavoritesAsync(Guid userId, CancellationToken cancellationToken = default);
}
