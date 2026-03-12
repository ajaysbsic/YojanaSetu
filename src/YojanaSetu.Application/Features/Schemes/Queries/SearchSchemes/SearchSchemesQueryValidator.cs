using FluentValidation;

namespace YojanaSetu.Application.Features.Schemes.Queries.SearchSchemes;

public sealed class SearchSchemesQueryValidator : AbstractValidator<SearchSchemesQuery>
{
    public SearchSchemesQueryValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Take)
            .InclusiveBetween(1, 100);
    }
}
