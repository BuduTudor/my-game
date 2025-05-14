using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class StartPresentingRoundCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}