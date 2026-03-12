namespace YojanaSetu.Application.Services.ProfileExtraction;

public sealed class ExtractedProfile
{
    public int Age { get; init; }
    public decimal Income { get; init; }
    public string Gender { get; init; } = string.Empty;
    public string Occupation { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public bool? IsStudent { get; init; }
    public bool? IsFarmer { get; init; }
    public bool? IsBusinessOwner { get; init; }
    public bool? IsDisabled { get; init; }
}