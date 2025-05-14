using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class SendSessionFinishedCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}