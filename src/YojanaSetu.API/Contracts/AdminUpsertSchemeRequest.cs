namespace YojanaSetu.API.Contracts;

public sealed class AdminUpsertSchemeRequest
{
    public string NameEnglish { get; init; } = string.Empty;
    public string? NameHindi { get; init; }
    public string DescriptionEnglish { get; init; } = string.Empty;
    public string? DescriptionHindi { get; init; }
    public string BenefitsEnglish { get; init; } = string.Empty;
    public string? BenefitsHindi { get; init; }
    public string EligibilityEnglish { get; init; } = string.Empty;
    public string? EligibilityHindi { get; init; }
    public string Ministry { get; init; } = "Unknown";
    public int MinAge { get; init; }
    public int MaxAge { get; init; } = 120;
    public decimal MinIncome { get; init; }
    public decimal MaxIncome { get; init; } = decimal.MaxValue;
    public string Gender { get; init; } = "Any";
    public string Category { get; init; } = "All";
    public bool IsFarmer { get; init; }
    public bool IsStudent { get; init; }
    public bool IsDisabled { get; init; }
    public bool IsBusinessOwner { get; init; }
    public string State { get; init; } = "All";
    public string ApplyUrl { get; init; } = string.Empty;
}