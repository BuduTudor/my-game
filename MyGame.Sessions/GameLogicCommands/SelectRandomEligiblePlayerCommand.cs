using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class SelectRandomEligiblePlayerCommand(Guid sessionId, Guid? excludedPlayer) : ICommand
{
    public Guid SessionId { get; } = sessionId;
    public Guid? ExcludedPlayer { get; } = excludedPlayer;
}
