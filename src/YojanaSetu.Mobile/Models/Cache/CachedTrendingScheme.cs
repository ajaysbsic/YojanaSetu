using SQLite;

namespace YojanaSetu.Mobile.Models.Cache;

[Table("cached_trending_schemes")]
public sealed class CachedTrendingScheme
{
    [PrimaryKey]
    public Guid SchemeId { get; set; }

    [Indexed]
    public DateTime CachedAtUtc { get; set; }

    public string SchemeName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ApplyUrl { get; set; } = string.Empty;
    public int Views { get; set; }
}