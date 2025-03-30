namespace MyGame.Security.Contracts.Services;

public interface IUserContext
{
    Guid Id { get; }
    string Username { get; }
}
