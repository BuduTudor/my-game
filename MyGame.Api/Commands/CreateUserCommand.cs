namespace MyGame.Api.Commands
{
    public class CreateUserCommand
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string PasswordConfirmation { get; set; }
    }
}
