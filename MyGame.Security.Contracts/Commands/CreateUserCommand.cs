using Mediator;
using MyGame.Security.Contracts.Responses;
using System.Text.Json.Serialization;

namespace MyGame.Security.Contracts.Commands;

public class CreateUserCommand : ICommand<AuthenticationResult>
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
    
    [JsonPropertyName("nickName")]
    public string NickName { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("passwordConfirmation")]
    public string PasswordConfirmation { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public string Language { get; set; } = "en";
}
