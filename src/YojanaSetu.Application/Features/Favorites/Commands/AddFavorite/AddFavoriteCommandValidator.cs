using FluentValidation;

namespace YojanaSetu.Application.Features.Favorites.Commands.AddFavorite;

public sealed class AddFavoriteCommandValidator : AbstractValidator<AddFavoriteCommand>
{
    public AddFavoriteCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.SchemeId).NotEmpty();
    }
}
