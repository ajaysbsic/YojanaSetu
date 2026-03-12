namespace YojanaSetu.Domain.Entities;

public sealed class UserProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public int Age { get; set; }
    public decimal Income { get; set; }
    public string Occupation { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsFarmer { get; set; }
    public bool IsStudent { get; set; }
    public bool IsDisabled { get; set; }
    public bool IsBusinessOwner { get; set; }
}
