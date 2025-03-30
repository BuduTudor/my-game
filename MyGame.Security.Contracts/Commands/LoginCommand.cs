using Mediator;
using MyGame.Security.Contracts.Responses;
using System.Text.Json.Serialization;

namespace MyGame.Security.Contracts.Commands;

public class LoginCommand : ICommand<AuthenticationResult>
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}
