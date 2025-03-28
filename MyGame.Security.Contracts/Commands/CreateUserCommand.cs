using Mediator;
using MyGame.Security.Contracts.Responses;

namespace MyGame.Security.Contracts.Commands;

public class CreateUserCommand : ICommand<AuthenticationResult>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PasswordConfirmation { get; set; } = string.Empty;
    public string Language { get; set; } = "en";
}
