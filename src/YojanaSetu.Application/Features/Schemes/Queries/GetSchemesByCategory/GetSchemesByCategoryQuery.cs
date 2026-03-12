using MediatR;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetSchemesByCategory;

public sealed class GetSchemesByCategoryQuery : IRequest<List<SchemeDto>>
{
    public string Category { get; init; } = string.Empty;
    public int Take { get; init; } = 50;
}
