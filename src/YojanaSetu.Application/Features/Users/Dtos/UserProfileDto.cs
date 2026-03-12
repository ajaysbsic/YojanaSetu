namespace YojanaSetu.Application.Features.Users.Dtos;

public sealed class UserProfileDto
{
    public Guid UserId { get; init; }
    public string PhoneNumber { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public int Age { get; init; }
    public decimal Income { get; init; }
    public string Occupation { get; init; } = string.Empty;
    public string Gender { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public bool IsFarmer { get; init; }
    public bool IsStudent { get; init; }
    public bool IsDisabled { get; init; }
    public bool IsBusinessOwner { get; init; }
}
