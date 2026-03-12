using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Services.Eligibility;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetEligibleSchemes;

public sealed class GetEligibleSchemesQueryHandler : IRequestHandler<GetEligibleSchemesQuery, List<EligibleSchemeResult>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ISchemeEligibilityService _schemeEligibilityService;

    public GetEligibleSchemesQueryHandler(IApplicationDbContext dbContext, ISchemeEligibilityService schemeEligibilityService)
    {
        _dbContext = dbContext;
        _schemeEligibilityService = schemeEligibilityService;
    }

    public async Task<List<EligibleSchemeResult>> Handle(GetEligibleSchemesQuery request, CancellationToken cancellationToken)
    {
        var persistedProfile = request.UserId is null
            ? null
            : await _dbContext.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == request.UserId.Value, cancellationToken);

        var persistedUser = request.UserId is null
            ? null
            : await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.UserId.Value, cancellationToken);

        var profile = new UserProfile
        {
            Age = request.Age > 0 ? request.Age : persistedProfile?.Age ?? 0,
            Income = request.Income > 0 ? request.Income : persistedProfile?.Income ?? 0,
            Gender = !string.IsNullOrWhiteSpace(request.Gender) ? request.Gender : persistedProfile?.Gender ?? string.Empty,
            Occupation = !string.IsNullOrWhiteSpace(request.Occupation) ? request.Occupation : persistedProfile?.Occupation ?? string.Empty,
            State = !string.IsNullOrWhiteSpace(request.State) ? request.State : persistedUser?.State ?? string.Empty,
            Category = !string.IsNullOrWhiteSpace(request.Category) ? request.Category : persistedProfile?.Category ?? string.Empty,
            IsFarmer = request.IsFarmer ?? persistedProfile?.IsFarmer ?? false,
            IsStudent = request.IsStudent ?? persistedProfile?.IsStudent ?? false,
            IsDisabled = request.IsDisabled ?? persistedProfile?.IsDisabled ?? false,
            IsBusinessOwner = request.IsBusinessOwner ?? persistedProfile?.IsBusinessOwner ?? false
        };

        var schemes = await _dbContext.Schemes
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _schemeEligibilityService.Evaluate(profile, schemes);
    }
}
