namespace YojanaSetu.Mobile.Models.Api;

public sealed class TrendingSchemeDto
{
    public Guid SchemeId { get; set; }
    public string SchemeName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ApplyUrl { get; set; } = string.Empty;
    public int Views { get; set; }
}
