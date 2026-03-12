using MediatR;
using YojanaSetu.Application.Features.Favorites.Dtos;

namespace YojanaSetu.Application.Features.Favorites.Queries.GetFavorites;

public sealed class GetFavoritesQuery : IRequest<List<FavoriteSchemeDto>>
{
    public Guid UserId { get; init; }
}
