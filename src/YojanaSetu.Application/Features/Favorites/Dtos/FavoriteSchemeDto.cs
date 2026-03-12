namespace YojanaSetu.Application.Features.Favorites.Dtos;

public sealed class FavoriteSchemeDto
{
    public Guid SchemeId { get; init; }
    public string SchemeName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Benefits { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string ApplyUrl { get; init; } = string.Empty;
    public DateTime FavoritedAt { get; init; }
}
