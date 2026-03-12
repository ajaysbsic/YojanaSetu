namespace YojanaSetu.Application.Services.Eligibility;

public sealed class UserProfile
{
    public int Age { get; init; }
    public string Gender { get; init; } = string.Empty;
    public decimal Income { get; init; }
    public string Occupation { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public bool IsStudent { get; init; }
    public bool IsFarmer { get; init; }
    public bool IsBusinessOwner { get; init; }
    public bool IsDisabled { get; init; }
}
