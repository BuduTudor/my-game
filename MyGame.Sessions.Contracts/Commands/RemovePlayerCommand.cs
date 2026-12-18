namespace MyGame.Sessions.Contracts.Commands;

public class RemovePlayerCommand(Guid playerId)
{
    public Guid PlayerId { get; } = playerId;
}