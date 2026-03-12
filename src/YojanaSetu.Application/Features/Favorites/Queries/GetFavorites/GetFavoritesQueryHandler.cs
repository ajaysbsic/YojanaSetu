using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Favorites.Dtos;

namespace YojanaSetu.Application.Features.Favorites.Queries.GetFavorites;

public sealed class GetFavoritesQueryHandler : IRequestHandler<GetFavoritesQuery, List<FavoriteSchemeDto>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetFavoritesQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<FavoriteSchemeDto>> Handle(GetFavoritesQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.UserFavorites
            .AsNoTracking()
            .Where(x => x.UserId == request.UserId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new FavoriteSchemeDto
            {
                SchemeId = x.Scheme.Id,
                SchemeName = x.Scheme.NameEnglish,
                Description = x.Scheme.DescriptionEnglish,
                Benefits = x.Scheme.BenefitsEnglish,
                Category = x.Scheme.Category,
                State = x.Scheme.State,
                ApplyUrl = x.Scheme.ApplyUrl,
                FavoritedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}
