using FluentValidation;
using YojanaSetu.Application.Features.Notifications;

namespace YojanaSetu.Application.Features.Notifications.Commands.TriggerNotifications;

public sealed class TriggerNotificationsCommandValidator : AbstractValidator<TriggerNotificationsCommand>
{
    private static readonly string[] AllowedTypes = [
        NotificationTriggerType.NewScheme,
        NotificationTriggerType.DeadlineNearing,
        NotificationTriggerType.StateRelease
    ];

    public TriggerNotificationsCommandValidator()
    {
        RuleFor(x => x.TriggerType)
            .NotEmpty()
            .Must(type => AllowedTypes.Contains(type.Trim().ToLowerInvariant()))
            .WithMessage($"Trigger type must be one of: {string.Join(", ", AllowedTypes)}");
    }
}