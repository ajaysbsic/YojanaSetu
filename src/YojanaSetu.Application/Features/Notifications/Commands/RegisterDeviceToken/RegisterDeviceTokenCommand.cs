using MediatR;

namespace YojanaSetu.Application.Features.Notifications.Commands.RegisterDeviceToken;

public sealed class RegisterDeviceTokenCommand : IRequest<Unit>
{
    public Guid UserId { get; init; }
    public string Token { get; init; } = string.Empty;
    public string Platform { get; init; } = string.Empty;
}