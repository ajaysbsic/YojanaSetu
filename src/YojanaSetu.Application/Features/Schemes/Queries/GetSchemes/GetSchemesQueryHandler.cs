using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetSchemes;

public sealed class GetSchemesQueryHandler : IRequestHandler<GetSchemesQuery, List<SchemeDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IConfigurationProvider _mapperConfiguration;

    public GetSchemesQueryHandler(IApplicationDbContext dbContext, IConfigurationProvider mapperConfiguration)
    {
        _dbContext = dbContext;
        _mapperConfiguration = mapperConfiguration;
    }

    public Task<List<SchemeDto>> Handle(GetSchemesQuery request, CancellationToken cancellationToken)
    {
        return _dbContext.Schemes
            .AsNoTracking()
            .OrderBy(s => s.NameEnglish)
            .ProjectTo<SchemeDto>(_mapperConfiguration)
            .ToListAsync(cancellationToken);
    }
}
