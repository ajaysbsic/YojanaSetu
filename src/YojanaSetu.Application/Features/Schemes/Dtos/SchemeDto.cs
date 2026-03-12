namespace YojanaSetu.Application.Features.Schemes.Dtos;

public sealed class SchemeDto
{
    public Guid Id { get; set; }
    public string NameEnglish { get; set; } = string.Empty;
    public string? NameHindi { get; set; }
    public string DescriptionEnglish { get; set; } = string.Empty;
    public string? DescriptionHindi { get; set; }
    public string BenefitsEnglish { get; set; } = string.Empty;
    public string? BenefitsHindi { get; set; }
    public string EligibilityEnglish { get; set; } = string.Empty;
    public string? EligibilityHindi { get; set; }
    public string Ministry { get; set; } = string.Empty;
    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    public decimal MinIncome { get; set; }
    public decimal MaxIncome { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsFarmer { get; set; }
    public bool IsStudent { get; set; }
    public bool IsDisabled { get; set; }
    public bool IsBusinessOwner { get; set; }
    public string State { get; set; } = string.Empty;
    public string ApplyUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime LastSyncedAt { get; set; }
}
