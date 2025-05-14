using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class PauseGameCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}