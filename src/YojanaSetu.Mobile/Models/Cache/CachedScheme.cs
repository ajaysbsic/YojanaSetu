using SQLite;

namespace YojanaSetu.Mobile.Models.Cache;

[Table("cached_schemes")]
public sealed class CachedScheme
{
    [PrimaryKey]
    public Guid SchemeId { get; set; }

    [Indexed]
    public DateTime CachedAtUtc { get; set; }

    public string NameEnglish { get; set; } = string.Empty;
    public string? NameHindi { get; set; }
    public string DescriptionEnglish { get; set; } = string.Empty;
    public string? DescriptionHindi { get; set; }
    public string BenefitsEnglish { get; set; } = string.Empty;
    public string? BenefitsHindi { get; set; }
    public string ApplyUrl { get; set; } = string.Empty;
    public DateTime LastSyncedAt { get; set; }
    public bool IsBookmarked { get; set; }
}
