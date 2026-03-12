using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Features.Notifications.Commands.RegisterDeviceToken;

public sealed class RegisterDeviceTokenCommandHandler : IRequestHandler<RegisterDeviceTokenCommand, Unit>
{
    private readonly IApplicationDbContext _dbContext;

    public RegisterDeviceTokenCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(RegisterDeviceTokenCommand request, CancellationToken cancellationToken)
    {
        var userExists = await _dbContext.Users.AnyAsync(x => x.Id == request.UserId, cancellationToken);
        if (!userExists)
        {
            throw new InvalidOperationException("User not found.");
        }

        var existing = await _dbContext.UserDeviceTokens
            .FirstOrDefaultAsync(x => x.Token == request.Token, cancellationToken);

        if (existing is null)
        {
            _dbContext.UserDeviceTokens.Add(new UserDeviceToken
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Token = request.Token,
                Platform = request.Platform,
                LastSeenAt = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            existing.UserId = request.UserId;
            existing.Platform = request.Platform;
            existing.LastSeenAt = DateTime.UtcNow;
            existing.IsActive = true;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}