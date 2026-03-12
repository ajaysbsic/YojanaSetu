using MediatR;
using YojanaSetu.Application.Features.Schemes.Dtos;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetSchemeById;

public sealed class GetSchemeByIdQuery : IRequest<SchemeDto?>
{
    public Guid Id { get; init; }
}
