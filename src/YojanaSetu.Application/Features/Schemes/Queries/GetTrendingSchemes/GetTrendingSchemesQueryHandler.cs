using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetTrendingSchemes;

public sealed class GetTrendingSchemesQueryHandler : IRequestHandler<GetTrendingSchemesQuery, List<TrendingSchemeDto>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetTrendingSchemesQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<TrendingSchemeDto>> Handle(GetTrendingSchemesQuery request, CancellationToken cancellationToken)
    {
        var fromDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-request.Days + 1));

        var query = await _dbContext.SchemeViews
            .AsNoTracking()
            .Where(x => x.Date >= fromDate)
            .GroupBy(x => x.SchemeId)
            .Select(g => new
            {
                SchemeId = g.Key,
                Views = g.Sum(x => x.Count)
            })
            .OrderByDescending(x => x.Views)
            .Take(request.Take)
            .Join(
                _dbContext.Schemes.AsNoTracking(),
                view => view.SchemeId,
                scheme => scheme.Id,
                (view, scheme) => new TrendingSchemeDto
                {
                    SchemeId = scheme.Id,
                    SchemeName = scheme.NameEnglish,
                    Category = scheme.Category,
                    State = scheme.State,
                    ApplyUrl = scheme.ApplyUrl,
                    Views = view.Views
                })
            .ToListAsync(cancellationToken);

        return query;
    }
}
