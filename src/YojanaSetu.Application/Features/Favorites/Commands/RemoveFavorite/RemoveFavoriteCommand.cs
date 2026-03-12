using MediatR;

namespace YojanaSetu.Application.Features.Favorites.Commands.RemoveFavorite;

public sealed class RemoveFavoriteCommand : IRequest
{
    public Guid UserId { get; init; }
    public Guid SchemeId { get; init; }
}
