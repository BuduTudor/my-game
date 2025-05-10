namespace MyGame.Security.Contracts.Services;

public class ImpersonatedUserContext(Guid id, string username) : IUserContext
{
    public Guid Id { get; } = id;

    public string Username { get; } = username;
}
