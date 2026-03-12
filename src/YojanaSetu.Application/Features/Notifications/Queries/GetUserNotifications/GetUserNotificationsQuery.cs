using MediatR;
using YojanaSetu.Application.Features.Notifications.Dtos;

namespace YojanaSetu.Application.Features.Notifications.Queries.GetUserNotifications;

public sealed class GetUserNotificationsQuery : IRequest<List<UserNotificationDto>>
{
    public Guid UserId { get; init; }
    public int Take { get; init; } = 20;
}