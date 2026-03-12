using MediatR;
using YojanaSetu.Application.Features.Users.Dtos;

namespace YojanaSetu.Application.Features.Users.Commands.UpsertUserProfile;

public sealed class UpsertUserProfileCommand : IRequest<UserProfileDto>
{
    public Guid UserId { get; init; }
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
