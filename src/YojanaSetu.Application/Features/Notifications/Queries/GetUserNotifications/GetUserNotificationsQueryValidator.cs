using FluentValidation;

namespace YojanaSetu.Application.Features.Notifications.Queries.GetUserNotifications;

public sealed class GetUserNotificationsQueryValidator : AbstractValidator<GetUserNotificationsQuery>
{
    public GetUserNotificationsQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Take).InclusiveBetween(1, 100);
    }
}