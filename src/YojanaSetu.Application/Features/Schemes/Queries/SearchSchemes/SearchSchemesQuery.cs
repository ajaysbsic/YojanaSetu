using MediatR;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.SearchSchemes;

public sealed class SearchSchemesQuery : IRequest<List<SchemeDto>>
{
    public string Query { get; init; } = string.Empty;
    public int Take { get; init; } = 20;
}
