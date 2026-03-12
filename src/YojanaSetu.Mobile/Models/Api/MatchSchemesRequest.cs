namespace YojanaSetu.Mobile.Models.Api;

public sealed class MatchSchemesRequest
{
    public int Age { get; set; }
    public decimal Income { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public bool IsFarmer { get; set; }
    public bool IsStudent { get; set; }
    public bool IsDisabled { get; set; }
    public bool IsBusinessOwner { get; set; }
}
