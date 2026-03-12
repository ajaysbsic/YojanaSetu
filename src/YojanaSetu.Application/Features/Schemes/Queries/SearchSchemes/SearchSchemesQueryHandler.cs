using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.SearchSchemes;

public sealed class SearchSchemesQueryHandler : IRequestHandler<SearchSchemesQuery, List<SchemeDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IConfigurationProvider _mapperConfiguration;

    public SearchSchemesQueryHandler(IApplicationDbContext dbContext, IConfigurationProvider mapperConfiguration)
    {
        _dbContext = dbContext;
        _mapperConfiguration = mapperConfiguration;
    }

    public Task<List<SchemeDto>> Handle(SearchSchemesQuery request, CancellationToken cancellationToken)
    {
        var normalizedQuery = request.Query.Trim();

        return _dbContext.Schemes
            .FromSqlInterpolated($@"
                SELECT s.*
                FROM schemes s
                WHERE to_tsvector('english',
                    coalesce(s.name_english, '') || ' ' ||
                    coalesce(s.description_english, '') || ' ' ||
                    coalesce(s.benefits_english, '') || ' ' ||
                    coalesce(s.ministry, '') || ' ' ||
                    coalesce(s.category, '')
                ) @@ plainto_tsquery('english', {normalizedQuery})
                ORDER BY ts_rank(
                    to_tsvector('english',
                        coalesce(s.name_english, '') || ' ' ||
                        coalesce(s.description_english, '') || ' ' ||
                        coalesce(s.benefits_english, '') || ' ' ||
                        coalesce(s.ministry, '') || ' ' ||
                        coalesce(s.category, '')
                    ),
                    plainto_tsquery('english', {normalizedQuery})
                ) DESC, s.name_english ASC")
            .AsNoTracking()
            .Take(request.Take)
            .ProjectTo<SchemeDto>(_mapperConfiguration)
            .ToListAsync(cancellationToken);
    }
}
