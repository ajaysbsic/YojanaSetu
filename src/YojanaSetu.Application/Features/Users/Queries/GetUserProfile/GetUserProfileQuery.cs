using MediatR;
using YojanaSetu.Application.Features.Users.Dtos;

namespace YojanaSetu.Application.Features.Users.Queries.GetUserProfile;

public sealed class GetUserProfileQuery : IRequest<UserProfileDto?>
{
    public Guid UserId { get; init; }
}
