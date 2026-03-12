using MediatR;

namespace YojanaSetu.Application.Features.Schemes.Commands.TrackSchemeView;

public sealed class TrackSchemeViewCommand : IRequest
{
    public Guid SchemeId { get; init; }
}
