using MediatR;

namespace YojanaSetu.Application.Features.Notifications.Commands.TriggerNotifications;

public sealed class TriggerNotificationsCommand : IRequest<int>
{
    public string TriggerType { get; init; } = string.Empty;
}