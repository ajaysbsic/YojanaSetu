using FluentValidation;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetEligibleSchemes;

public sealed class GetEligibleSchemesQueryValidator : AbstractValidator<GetEligibleSchemesQuery>
{
    public GetEligibleSchemesQueryValidator()
    {
        RuleFor(x => x.UserId)
            .Must(x => x is null || x != Guid.Empty)
            .WithMessage("UserId must be a valid GUID when provided.");

        RuleFor(x => x.Age)
            .InclusiveBetween(0, 120)
            .When(x => x.UserId is null || x.Age > 0);

        RuleFor(x => x.Income)
            .GreaterThanOrEqualTo(0)
            .When(x => x.UserId is null || x.Income > 0);

        RuleFor(x => x.Gender)
            .MaximumLength(30);

        RuleFor(x => x.Occupation).MaximumLength(100);

        RuleFor(x => x.State)
            .MaximumLength(100);

        RuleFor(x => x.Category)
            .MaximumLength(50);

        RuleFor(x => x)
            .Must(x => x.UserId is not null || (!string.IsNullOrWhiteSpace(x.Gender)
                && !string.IsNullOrWhiteSpace(x.State)
                && !string.IsNullOrWhiteSpace(x.Category)))
            .WithMessage("Either UserId must be provided, or Gender, State and Category must be provided.");
    }
}
