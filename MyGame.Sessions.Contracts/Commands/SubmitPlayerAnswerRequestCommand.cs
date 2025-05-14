using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class SubmitPlayerAnswerRequestCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}