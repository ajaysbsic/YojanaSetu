using YojanaSetu.Mobile.Models.Api;

namespace YojanaSetu.Mobile.Services.State;

public sealed class ResultsStateStore : IResultsStateStore
{
    public IReadOnlyList<SchemeDto> CurrentResults { get; set; } = [];
    public IReadOnlyDictionary<Guid, int> MatchScores { get; set; } = new Dictionary<Guid, int>();
    public string StatusMessage { get; set; } = string.Empty;
}
