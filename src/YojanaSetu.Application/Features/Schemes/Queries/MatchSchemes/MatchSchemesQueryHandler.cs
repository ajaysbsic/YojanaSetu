using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Schemes.Dtos;
using YojanaSetu.Application.Services.Eligibility;

namespace YojanaSetu.Application.Features.Schemes.Queries.MatchSchemes;

public sealed class MatchSchemesQueryHandler : IRequestHandler<MatchSchemesQuery, List<SchemeDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IConfigurationProvider _mapperConfiguration;
    private readonly ISchemeEligibilityService _schemeEligibilityService;

    public MatchSchemesQueryHandler(
        IApplicationDbContext dbContext,
        IConfigurationProvider mapperConfiguration,
        ISchemeEligibilityService schemeEligibilityService)
    {
        _dbContext = dbContext;
        _mapperConfiguration = mapperConfiguration;
        _schemeEligibilityService = schemeEligibilityService;
    }

    public async Task<List<SchemeDto>> Handle(MatchSchemesQuery request, CancellationToken cancellationToken)
    {
        var profile = new UserProfile
        {
            Age = request.Age,
            Income = request.Income,
            Gender = request.Gender,
            Occupation = request.Occupation,
            State = request.State,
            Category = request.Category,
            IsFarmer = request.IsFarmer,
            IsStudent = request.IsStudent,
            IsDisabled = request.IsDisabled,
            IsBusinessOwner = request.IsBusinessOwner
        };

        var eligibleSchemeIds = _schemeEligibilityService
            .Evaluate(profile, await _dbContext.Schemes.AsNoTracking().ToListAsync(cancellationToken))
            .Select(x => x.SchemeId)
            .ToHashSet();

        return await _dbContext.Schemes
            .AsNoTracking()
            .Where(s => eligibleSchemeIds.Contains(s.Id))
            .OrderBy(s => s.NameEnglish)
            .ProjectTo<SchemeDto>(_mapperConfiguration)
            .ToListAsync(cancellationToken);
    }
}
