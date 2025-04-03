using FluentValidation;
using MyGame.Sessions.Contracts.Commands;

namespace MyGame.Sessions.Validators;

internal class CreateGameSessionCommandValidator : AbstractValidator<CreateGameSessionCommand>
{
    public CreateGameSessionCommandValidator()
    {
        RuleFor(x => x.MaximumNumberOfPlayers).LessThanOrEqualTo(8);
        RuleFor(x => x.MaximumNumberOfPlayers).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Name).NotEmpty();
    }
}
