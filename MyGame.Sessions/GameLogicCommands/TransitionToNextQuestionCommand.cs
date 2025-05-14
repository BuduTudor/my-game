using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class TransitionToNextQuestionCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}