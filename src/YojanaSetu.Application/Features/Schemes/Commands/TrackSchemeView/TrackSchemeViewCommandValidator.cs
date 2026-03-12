using FluentValidation;

namespace YojanaSetu.Application.Features.Schemes.Commands.TrackSchemeView;

public sealed class TrackSchemeViewCommandValidator : AbstractValidator<TrackSchemeViewCommand>
{
    public TrackSchemeViewCommandValidator()
    {
        RuleFor(x => x.SchemeId).NotEmpty();
    }
}
