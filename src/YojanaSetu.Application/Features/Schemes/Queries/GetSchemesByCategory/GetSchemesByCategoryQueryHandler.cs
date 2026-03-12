using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetSchemesByCategory;

public sealed class GetSchemesByCategoryQueryHandler : IRequestHandler<GetSchemesByCategoryQuery, List<SchemeDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IConfigurationProvider _mapperConfiguration;

    public GetSchemesByCategoryQueryHandler(IApplicationDbContext dbContext, IConfigurationProvider mapperConfiguration)
    {
        _dbContext = dbContext;
        _mapperConfiguration = mapperConfiguration;
    }

    public Task<List<SchemeDto>> Handle(GetSchemesByCategoryQuery request, CancellationToken cancellationToken)
    {
        var normalizedCategory = request.Category.Trim();
        var lowerCategory = normalizedCategory.ToLower();

        var query = _dbContext.Schemes.AsNoTracking();

        query = lowerCategory switch
        {
            "farmer" => query.Where(x => x.IsFarmer || x.Category.ToLower() == lowerCategory),
            "student" => query.Where(x => x.IsStudent || x.Category.ToLower() == lowerCategory),
            "women" => query.Where(x => x.Gender.ToLower() == "female" || x.Category.ToLower() == lowerCategory),
            "business" => query.Where(x => x.IsBusinessOwner || x.Category.ToLower() == lowerCategory),
            "startup" => query.Where(x => x.IsBusinessOwner || x.Category.ToLower() == lowerCategory),
            "housing" => query.Where(x => x.NameEnglish.ToLower().Contains("housing")
                || x.NameEnglish.ToLower().Contains("awas")
                || x.Category.ToLower() == lowerCategory),
            "senior citizens" => query.Where(x => x.MinAge >= 55 || x.Category.ToLower() == lowerCategory),
            "healthcare" => query.Where(x => x.NameEnglish.ToLower().Contains("health")
                || x.DescriptionEnglish.ToLower().Contains("health")
                || x.Category.ToLower() == lowerCategory),
            _ => query.Where(x => x.Category.ToLower() == lowerCategory)
        };

        return query
            .OrderBy(x => x.NameEnglish)
            .Take(request.Take)
            .ProjectTo<SchemeDto>(_mapperConfiguration)
            .ToListAsync(cancellationToken);
    }
}
