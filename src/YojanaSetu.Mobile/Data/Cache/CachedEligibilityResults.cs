using YojanaSetu.Mobile.Models.Api;

namespace YojanaSetu.Mobile.Data.Cache;

public sealed class CachedEligibilityResults
{
    public IReadOnlyList<SchemeDto> Schemes { get; init; } = [];
    public IReadOnlyDictionary<Guid, int> MatchScores { get; init; } = new Dictionary<Guid, int>();
}