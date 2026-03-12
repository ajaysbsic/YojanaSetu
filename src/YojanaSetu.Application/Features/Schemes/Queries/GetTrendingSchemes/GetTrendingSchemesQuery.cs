using MediatR;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetTrendingSchemes;

public sealed class GetTrendingSchemesQuery : IRequest<List<TrendingSchemeDto>>
{
    public int Days { get; init; } = 7;
    public int Take { get; init; } = 10;
}
