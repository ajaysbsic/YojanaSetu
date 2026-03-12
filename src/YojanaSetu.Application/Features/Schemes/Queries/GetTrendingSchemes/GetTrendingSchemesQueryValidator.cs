using FluentValidation;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetTrendingSchemes;

public sealed class GetTrendingSchemesQueryValidator : AbstractValidator<GetTrendingSchemesQuery>
{
    public GetTrendingSchemesQueryValidator()
    {
        RuleFor(x => x.Days).InclusiveBetween(1, 90);
        RuleFor(x => x.Take).InclusiveBetween(1, 50);
    }
}
