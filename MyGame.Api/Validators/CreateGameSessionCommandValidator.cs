using FluentValidation;
using MyGame.Api.Commands;

namespace MyGame.Api.Validators
{
    public class CreateGameSessionCommandValidator : AbstractValidator<CreateGameSessionCommand>
    {
        public CreateGameSessionCommandValidator()
        {
            RuleFor(x => x.MaximumNumberOfPlayers).LessThanOrEqualTo(8);
            RuleFor(x => x.MaximumNumberOfPlayers).GreaterThanOrEqualTo(1);
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
