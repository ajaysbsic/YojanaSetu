using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Users.Dtos;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Features.Users.Commands.UpsertUserProfile;

public sealed class UpsertUserProfileCommandHandler : IRequestHandler<UpsertUserProfileCommand, UserProfileDto>
{
    private readonly IApplicationDbContext _dbContext;

    public UpsertUserProfileCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserProfileDto> Handle(UpsertUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.UserId, cancellationToken)
            ?? throw new InvalidOperationException("User not found.");

        var profile = await _dbContext.UserProfiles
            .FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);

        if (profile is null)
        {
            profile = new UserProfile
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.UserProfiles.Add(profile);
        }

        profile.Age = request.Age;
        profile.Income = request.Income;
        profile.Occupation = request.Occupation.Trim();
        profile.Gender = request.Gender.Trim();
        profile.Category = request.Category.Trim();
        profile.IsFarmer = request.IsFarmer;
        profile.IsStudent = request.IsStudent;
        profile.IsDisabled = request.IsDisabled;
        profile.IsBusinessOwner = request.IsBusinessOwner;

        await _dbContext.SaveChangesAsync(cancellationToken);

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
