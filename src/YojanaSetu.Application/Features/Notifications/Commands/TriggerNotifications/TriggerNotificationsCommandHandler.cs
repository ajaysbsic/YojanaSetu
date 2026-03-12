using MediatR;
using YojanaSetu.Application.Services.Notifications;

namespace YojanaSetu.Application.Features.Notifications.Commands.TriggerNotifications;

public sealed class TriggerNotificationsCommandHandler : IRequestHandler<TriggerNotificationsCommand, int>
{
    private readonly INotificationTriggerService _triggerService;

    public TriggerNotificationsCommandHandler(INotificationTriggerService triggerService)
    {
        _triggerService = triggerService;
    }

    public Task<int> Handle(TriggerNotificationsCommand request, CancellationToken cancellationToken)
    {
        return _triggerService.TriggerAsync(request.TriggerType, cancellationToken);
    }
}