using MyGame.Api.Commands;
using MyGame.Api.Models;

namespace MyGame.Api.Services
{
    public interface IAuthenticationService
    {
        Task<AuthenticationResult> AuthenticateAsync(UserCredentials credentials);
        Task<AuthenticationResult> RegisterAsync(CreateUserCommand command);
    }
}
