using MediatR;
using YojanaSetu.Application.Features.Users.Dtos;

namespace YojanaSetu.Application.Features.Users.Commands.CreateUser;

public sealed class CreateUserCommand : IRequest<UserDto>
{
    public string PhoneNumber { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
}
