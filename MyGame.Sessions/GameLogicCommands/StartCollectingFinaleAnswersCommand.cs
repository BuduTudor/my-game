using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class StartCollectingFinaleAnswersCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}
