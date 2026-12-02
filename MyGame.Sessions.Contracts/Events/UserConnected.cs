namespace MyGame.Sessions.Contracts.Events;

public class UserConnected(Guid userId) : Event
{
    public Guid UserId { get; } = userId;
}