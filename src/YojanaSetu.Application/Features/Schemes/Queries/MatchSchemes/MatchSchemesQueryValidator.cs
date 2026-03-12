using FluentValidation;

namespace YojanaSetu.Application.Features.Schemes.Queries.MatchSchemes;

public sealed class MatchSchemesQueryValidator : AbstractValidator<MatchSchemesQuery>
{
    public MatchSchemesQueryValidator()
    {
        RuleFor(x => x.Age)
            .InclusiveBetween(0, 120);

        RuleFor(x => x.Income)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Gender)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(x => x.Occupation)
            .MaximumLength(100);

        RuleFor(x => x.Category)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.State)
            .NotEmpty()
            .MaximumLength(100);
    }
}
