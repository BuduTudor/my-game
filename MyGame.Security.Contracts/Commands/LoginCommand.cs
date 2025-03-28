using Mediator;
using MyGame.Security.Contracts.Responses;

namespace MyGame.Security.Contracts.Commands;

public class LoginCommand : ICommand<AuthenticationResult>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
