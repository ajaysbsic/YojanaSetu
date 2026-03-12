using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Users.Dtos;

namespace YojanaSetu.Application.Features.Users.Queries.GetUserProfile;

public sealed class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserProfileDto?>
{
    private readonly IApplicationDbContext _dbContext;

    public GetUserProfileQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserProfileDto?> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.UserId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var profile = await _dbContext.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);

        if (profile is null)
        {
            return null;
        }

        return new UserProfileDto
        {
            UserId = user.Id,
            PhoneNumber = user.PhoneNumber,
            State = user.State,
            Age = profile.Age,
            Income = profile.Income,
            Occupation = profile.Occupation,
            Gender = profile.Gender,
            Category = profile.Category,
            IsFarmer = profile.IsFarmer,
            IsStudent = profile.IsStudent,
            IsDisabled = profile.IsDisabled,
            IsBusinessOwner = profile.IsBusinessOwner
        };
    }
}
