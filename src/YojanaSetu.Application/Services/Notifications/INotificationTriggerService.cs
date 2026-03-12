namespace YojanaSetu.Application.Services.Notifications;

public interface INotificationTriggerService
{
    Task<int> TriggerAsync(string triggerType, CancellationToken cancellationToken = default);
}