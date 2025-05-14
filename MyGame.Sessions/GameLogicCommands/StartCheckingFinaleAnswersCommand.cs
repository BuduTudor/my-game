using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class StartCheckingFinaleAnswersCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}
