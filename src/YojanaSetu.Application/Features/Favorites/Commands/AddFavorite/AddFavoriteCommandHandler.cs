using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Features.Favorites.Commands.AddFavorite;

public sealed class AddFavoriteCommandHandler : IRequestHandler<AddFavoriteCommand>
{
    private readonly IApplicationDbContext _dbContext;

    public AddFavoriteCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        var userExists = await _dbContext.Users.AnyAsync(x => x.Id == request.UserId, cancellationToken);
        if (!userExists)
        {
            throw new InvalidOperationException("User not found.");
        }

        var schemeExists = await _dbContext.Schemes.AnyAsync(x => x.Id == request.SchemeId, cancellationToken);
        if (!schemeExists)
        {
            throw new InvalidOperationException("Scheme not found.");
        }

        var exists = await _dbContext.UserFavorites
            .AnyAsync(x => x.UserId == request.UserId && x.SchemeId == request.SchemeId, cancellationToken);

        if (exists)
        {
            return;
        }

        _dbContext.UserFavorites.Add(new UserFavorite
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            SchemeId = request.SchemeId,
            CreatedAt = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
