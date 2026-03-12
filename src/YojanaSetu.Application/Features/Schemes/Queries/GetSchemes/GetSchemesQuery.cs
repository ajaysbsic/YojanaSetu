using MediatR;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetSchemes;

public sealed class GetSchemesQuery : IRequest<List<SchemeDto>>
{
}
