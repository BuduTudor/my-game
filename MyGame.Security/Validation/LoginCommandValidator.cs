using FluentValidation;
using MyGame.Security.Contracts.Commands;

namespace MyGame.Security.Validation;

internal class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Required");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Required");
    }
}
