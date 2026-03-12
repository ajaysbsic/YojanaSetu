namespace YojanaSetu.API.Contracts;

public sealed class MatchSchemesRequest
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
