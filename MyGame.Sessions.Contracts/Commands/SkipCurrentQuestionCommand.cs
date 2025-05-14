using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class SkipCurrentQuestionCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}