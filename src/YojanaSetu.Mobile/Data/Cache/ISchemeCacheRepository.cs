using YojanaSetu.Mobile.Models.Api;

namespace YojanaSetu.Mobile.Data.Cache;

public interface ISchemeCacheRepository
{
    Task SaveMatchedSchemesAsync(IEnumerable<SchemeDto> schemes);
    Task<IReadOnlyList<SchemeDto>> GetCachedMatchedSchemesAsync();
    Task SaveLastEligibilityResultsAsync(IEnumerable<SchemeDto> schemes, IReadOnlyDictionary<Guid, int>? matchScores = null);
    Task<CachedEligibilityResults> GetLastEligibilityResultsAsync();
    Task SaveCategoriesAsync(IEnumerable<string> categories);
    Task<IReadOnlyList<string>> GetCachedCategoriesAsync();
    Task SaveTrendingSchemesAsync(IEnumerable<TrendingSchemeDto> schemes);
    Task<IReadOnlyList<TrendingSchemeDto>> GetCachedTrendingSchemesAsync();
    Task SaveTopSchemesAsync(IEnumerable<SchemeDto> schemes);
    Task<IReadOnlyList<SchemeDto>> GetCachedTopSchemesAsync();
    Task<IReadOnlyList<SchemeDto>> GetBookmarkedSchemesAsync();
    Task<SchemeDto?> GetCachedSchemeByIdAsync(Guid schemeId);
    Task ToggleBookmarkAsync(Guid schemeId);
    Task<HashSet<Guid>> GetBookmarkedIdsAsync();
}
