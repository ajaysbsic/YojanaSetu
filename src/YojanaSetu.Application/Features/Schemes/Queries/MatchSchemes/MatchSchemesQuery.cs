using MediatR;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.MatchSchemes;

public sealed class MatchSchemesQuery : IRequest<List<SchemeDto>>
{
    public int Age { get; init; }
    public decimal Income { get; init; }
    public string Gender { get; init; } = string.Empty;
    public string Occupation { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public bool IsFarmer { get; init; }
    public bool IsStudent { get; init; }
    public bool IsDisabled { get; init; }
    public bool IsBusinessOwner { get; init; }
}
