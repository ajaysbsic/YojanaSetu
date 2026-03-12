using FluentValidation;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetSchemesByCategory;

public sealed class GetSchemesByCategoryQueryValidator : AbstractValidator<GetSchemesByCategoryQuery>
{
    public GetSchemesByCategoryQueryValidator()
    {
        RuleFor(x => x.Category)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Take)
            .InclusiveBetween(1, 200);
    }
}
