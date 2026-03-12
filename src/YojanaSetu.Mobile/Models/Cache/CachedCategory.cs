using SQLite;

namespace YojanaSetu.Mobile.Models.Cache;

[Table("cached_categories")]
public sealed class CachedCategory
{
    [PrimaryKey]
    public string Name { get; set; } = string.Empty;

    [Indexed]
    public DateTime CachedAtUtc { get; set; }
}