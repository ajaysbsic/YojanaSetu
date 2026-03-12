namespace YojanaSetu.Mobile.Models.Api;

public sealed class FavoriteSchemeDto
{
    public Guid SchemeId { get; set; }
    public string SchemeName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Benefits { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ApplyUrl { get; set; } = string.Empty;
    public DateTime FavoritedAt { get; set; }
}
