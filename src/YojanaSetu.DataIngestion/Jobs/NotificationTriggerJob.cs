using YojanaSetu.Application.Features.Notifications;
using YojanaSetu.Application.Services.Notifications;

namespace YojanaSetu.DataIngestion.Jobs;

public sealed class NotificationTriggerJob
{
    private readonly INotificationTriggerService _triggerService;
    private readonly ILogger<NotificationTriggerJob> _logger;

    public NotificationTriggerJob(INotificationTriggerService triggerService, ILogger<NotificationTriggerJob> logger)
    {
        _triggerService = triggerService;
        _logger = logger;
    }

    public async Task RunNewSchemeAsync()
    {
        var count = await _triggerService.TriggerAsync(NotificationTriggerType.NewScheme);
        _logger.LogInformation("New-scheme notification trigger created {Count} notifications", count);
    }

    public async Task RunDeadlineNearingAsync()
    {
        var count = await _triggerService.TriggerAsync(NotificationTriggerType.DeadlineNearing);
        _logger.LogInformation("Deadline-nearing notification trigger created {Count} notifications", count);
    }

    public async Task RunStateReleaseAsync()
    {
        var count = await _triggerService.TriggerAsync(NotificationTriggerType.StateRelease);
        _logger.LogInformation("State-release notification trigger created {Count} notifications", count);
    }
}