namespace MyGame.Api.Commands;

public class CreateUserCommand
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PasswordConfirmation { get; set; } = string.Empty;
    public string Language { get; set; } = "en";
}
