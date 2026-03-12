namespace YojanaSetu.Application.Services.Eligibility;

public sealed class EligibleSchemeResult
{
    public Guid SchemeId { get; init; }
    public string SchemeName { get; init; } = string.Empty;
    public int MatchScore { get; init; }
    public string WhyEligible { get; init; } = string.Empty;
    public string ApplyUrl { get; init; } = string.Empty;
}
