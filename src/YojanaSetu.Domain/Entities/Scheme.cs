namespace YojanaSetu.Domain.Entities;

public class Scheme : BaseEntity
{
    public string NameEnglish { get; set; } = string.Empty;
    public string? NameHindi { get; set; }
    public string DescriptionEnglish { get; set; } = string.Empty;
    public string? DescriptionHindi { get; set; }
    public string BenefitsEnglish { get; set; } = string.Empty;
    public string? BenefitsHindi { get; set; }
    public string EligibilityEnglish { get; set; } = string.Empty;
    public string? EligibilityHindi { get; set; }
    public string Ministry { get; set; } = "Unknown";
    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    public decimal MinIncome { get; set; }
    public decimal MaxIncome { get; set; }
    public string Gender { get; set; } = "Any";
    public string Category { get; set; } = "All";
    public bool IsFarmer { get; set; }
    public bool IsStudent { get; set; }
    public bool IsDisabled { get; set; }
    public bool IsBusinessOwner { get; set; }
    public string State { get; set; } = "All";
    public string ApplyUrl { get; set; } = string.Empty;
    public DateTime LastSyncedAt { get; set; }
    public ICollection<SchemeSourceRecord> SourceRecords { get; set; } = [];
    public ICollection<UserFavorite> FavoritedBy { get; set; } = [];
    public ICollection<SchemeView> Views { get; set; } = [];
}
