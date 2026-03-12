namespace YojanaSetu.Mobile.Models.Ui;

public sealed class SchemeListItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LastUpdatedText { get; set; } = string.Empty;
    public string ApplyUrl { get; set; } = string.Empty;
    public string Benefits { get; set; } = string.Empty;
    public bool IsBookmarked { get; set; }
    public bool HasMatchScore { get; set; }
    public string MatchScoreText { get; set; } = string.Empty;
}
