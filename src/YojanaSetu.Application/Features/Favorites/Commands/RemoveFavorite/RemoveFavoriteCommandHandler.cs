using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;

namespace YojanaSetu.Application.Features.Favorites.Commands.RemoveFavorite;

public sealed class RemoveFavoriteCommandHandler : IRequestHandler<RemoveFavoriteCommand>
{
    private readonly IApplicationDbContext _dbContext;

    public RemoveFavoriteCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var favorite = await _dbContext.UserFavorites
            .FirstOrDefaultAsync(x => x.UserId == request.UserId && x.SchemeId == request.SchemeId, cancellationToken);

        if (favorite is null)
        {
            return;
        }

        _dbContext.UserFavorites.Remove(favorite);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
