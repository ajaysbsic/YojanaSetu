using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Users.Dtos;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Features.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IApplicationDbContext _dbContext;

    public CreateUserCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var phone = request.PhoneNumber.Trim();
        var state = request.State.Trim();

        var existing = await _dbContext.Users
            .FirstOrDefaultAsync(x => x.PhoneNumber == phone, cancellationToken);

        if (existing is not null)
        {
            if (!string.Equals(existing.State, state, StringComparison.OrdinalIgnoreCase))
            {
                existing.State = state;
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            return new UserDto
            {
                Id = existing.Id,
                PhoneNumber = existing.PhoneNumber,
                State = existing.State,
                Role = existing.Role,
                CreatedAt = existing.CreatedAt
            };
        }

        var hasAnyUser = await _dbContext.Users.AnyAsync(cancellationToken);
        var role = hasAnyUser ? "User" : "Admin";

        var user = new User
        {
            Id = Guid.NewGuid(),
            PhoneNumber = phone,
            State = state,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new UserDto
        {
            Id = user.Id,
            PhoneNumber = user.PhoneNumber,
            State = user.State,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}
