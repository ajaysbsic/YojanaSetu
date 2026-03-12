using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetSchemeById;

public sealed class GetSchemeByIdQueryHandler : IRequestHandler<GetSchemeByIdQuery, SchemeDto?>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IConfigurationProvider _mapperConfiguration;

    public GetSchemeByIdQueryHandler(IApplicationDbContext dbContext, IConfigurationProvider mapperConfiguration)
    {
        _dbContext = dbContext;
        _mapperConfiguration = mapperConfiguration;
    }

    public Task<SchemeDto?> Handle(GetSchemeByIdQuery request, CancellationToken cancellationToken)
    {
        return _dbContext.Schemes
            .AsNoTracking()
            .Where(s => s.Id == request.Id)
            .ProjectTo<SchemeDto>(_mapperConfiguration)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
