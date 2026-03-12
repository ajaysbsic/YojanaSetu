namespace YojanaSetu.Application.Features.Schemes.Dtos;

public sealed class TrendingSchemeDto
{
    public Guid SchemeId { get; init; }
    public string SchemeName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string ApplyUrl { get; init; } = string.Empty;
    public int Views { get; init; }
}
