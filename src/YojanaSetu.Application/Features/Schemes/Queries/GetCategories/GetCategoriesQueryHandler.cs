using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetCategories;

public sealed class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<string>>
{
    private static readonly string[] DefaultCategories =
    [
        "Farmer",
        "Student",
        "Women",
        "Business",
        "Startup",
        "Housing",
        "Senior Citizens",
        "Healthcare"
    ];

    private readonly IApplicationDbContext _dbContext;

    public GetCategoriesQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<string>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var fromSchemes = await _dbContext.Schemes
            .AsNoTracking()
            .Select(x => x.Category)
            .Where(x => !string.IsNullOrWhiteSpace(x) && x.ToLower() != "all")
            .Distinct()
            .ToListAsync(cancellationToken);

        return DefaultCategories
            .Concat(fromSchemes)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x)
            .ToList();
    }
}
