using MediatR;

namespace YojanaSetu.Application.Features.Favorites.Commands.AddFavorite;

public sealed class AddFavoriteCommand : IRequest
{
    public Guid UserId { get; init; }
    public Guid SchemeId { get; init; }
}
