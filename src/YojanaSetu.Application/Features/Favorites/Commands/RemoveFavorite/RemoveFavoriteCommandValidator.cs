using FluentValidation;

namespace YojanaSetu.Application.Features.Favorites.Commands.RemoveFavorite;

public sealed class RemoveFavoriteCommandValidator : AbstractValidator<RemoveFavoriteCommand>
{
    public RemoveFavoriteCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.SchemeId).NotEmpty();
    }
}
