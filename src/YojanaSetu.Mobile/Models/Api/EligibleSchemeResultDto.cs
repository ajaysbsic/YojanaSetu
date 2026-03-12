namespace YojanaSetu.Mobile.Models.Api;

public sealed class EligibleSchemeResultDto
{
    public Guid SchemeId { get; set; }
    public string SchemeName { get; set; } = string.Empty;
    public int MatchScore { get; set; }
    public string WhyEligible { get; set; } = string.Empty;
    public string ApplyUrl { get; set; } = string.Empty;
}