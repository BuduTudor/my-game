using Mediator;

namespace MyGame.Sessions.GameLogicCommands;

public class DisplaySponsoredQuestionCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
}