using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class SetShowmanDecidingStateCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}