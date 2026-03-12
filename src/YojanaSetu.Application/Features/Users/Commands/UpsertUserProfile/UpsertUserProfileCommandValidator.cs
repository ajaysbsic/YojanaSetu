using FluentValidation;

namespace YojanaSetu.Application.Features.Users.Commands.UpsertUserProfile;

public sealed class UpsertUserProfileCommandValidator : AbstractValidator<UpsertUserProfileCommand>
{
    public UpsertUserProfileCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Age).InclusiveBetween(0, 120);
        RuleFor(x => x.Income).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Occupation).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Gender).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(50);
    }
}
