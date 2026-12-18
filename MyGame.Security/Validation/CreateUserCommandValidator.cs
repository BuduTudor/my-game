using FluentValidation;
using MyGame.Security.Contracts.Commands;

namespace MyGame.Security.Validation;

internal class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Required");
        RuleFor(x => x.Username).EmailAddress().WithMessage("Invalid email address");
        RuleFor(x => x.NickName).NotEmpty().WithMessage("Required");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Required");
        RuleFor(x => x.Password).Equal(x => x.PasswordConfirmation).WithMessage("Passwords are not equal");
        RuleFor(x => x.Password).MinimumLength(8);
        RuleFor(x => x.Language).NotEmpty().WithMessage("Required").MaximumLength(8);
    }
}
