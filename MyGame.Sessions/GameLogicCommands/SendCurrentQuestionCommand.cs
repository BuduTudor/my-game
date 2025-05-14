using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class SendCurrentQuestionCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}