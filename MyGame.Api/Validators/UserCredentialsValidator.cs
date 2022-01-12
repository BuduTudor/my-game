using FluentValidation;
using MyGame.Api.Models;

namespace MyGame.Api.Validators
{
    public class UserCredentialsValidator : AbstractValidator<UserCredentials>
    {
        public UserCredentialsValidator()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Required");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Required");
        }
    }
}
