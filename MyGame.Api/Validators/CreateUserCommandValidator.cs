using FluentValidation;
using MyGame.Api.Commands;

namespace MyGame.Api.Validators
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Required");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Required");
            RuleFor(x => x.Password).Equal(x => x.PasswordConfirmation).WithMessage("Passwords are not equal");
            RuleFor(x => x.Password).MinimumLength(8);
        }
    }
}
