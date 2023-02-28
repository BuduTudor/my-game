using MyGame.Api.Commands;
using MyGame.Api.Models;

namespace MyGame.Api.Services;

public interface IAuthenticationService
{
    Task<AuthenticationResult> AuthenticateAsync(UserCredentials credentials, CancellationToken cancellationToken);
    Task<AuthenticationResult> RegisterAsync(CreateUserCommand command, CancellationToken cancellationToken);
}
