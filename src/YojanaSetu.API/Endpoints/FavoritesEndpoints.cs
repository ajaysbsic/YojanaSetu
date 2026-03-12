using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaSetu.API.Contracts;
using YojanaSetu.Application.Features.Favorites.Commands.AddFavorite;
using YojanaSetu.Application.Features.Favorites.Commands.RemoveFavorite;
using YojanaSetu.Application.Features.Favorites.Dtos;
using YojanaSetu.Application.Features.Favorites.Queries.GetFavorites;

namespace YojanaSetu.API.Endpoints;

public static class FavoritesEndpoints
{
    public static IEndpointRouteBuilder MapFavoritesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/favorite", async ([FromBody] FavoriteRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            await sender.Send(new AddFavoriteCommand
            {
                UserId = request.UserId,
                SchemeId = request.SchemeId
            }, cancellationToken);

            return Results.Ok();
        })
        .WithName("AddFavorite")
        .WithTags("Favorites")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        app.MapGet("/api/favorites", async ([FromQuery] Guid userId, ISender sender, CancellationToken cancellationToken) =>
        {
            if (userId == Guid.Empty)
            {
                return Results.BadRequest(new { message = "userId is required." });
            }

            var favorites = await sender.Send(new GetFavoritesQuery { UserId = userId }, cancellationToken);
            return Results.Ok(favorites);
        })
        .WithName("GetFavorites")
        .WithTags("Favorites")
        .Produces<List<FavoriteSchemeDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        app.MapDelete("/api/favorite/{schemeId:guid}", async ([FromRoute] Guid schemeId, [FromQuery] Guid userId, ISender sender, CancellationToken cancellationToken) =>
        {
            if (userId == Guid.Empty)
            {
                return Results.BadRequest(new { message = "userId is required." });
            }

            if (schemeId == Guid.Empty)
            {
                return Results.BadRequest(new { message = "schemeId must be a valid GUID." });
            }

            await sender.Send(new RemoveFavoriteCommand
            {
                UserId = userId,
                SchemeId = schemeId
            }, cancellationToken);

            return Results.Ok();
        })
        .WithName("RemoveFavorite")
        .WithTags("Favorites")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        return app;
    }
}
