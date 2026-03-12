using YojanaSetu.Mobile.Models.Api;

namespace YojanaSetu.Mobile.Services.State;

public interface IResultsStateStore
{
    IReadOnlyList<SchemeDto> CurrentResults { get; set; }
    IReadOnlyDictionary<Guid, int> MatchScores { get; set; }
    string StatusMessage { get; set; }
}
