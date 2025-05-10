using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class SubmitFinaleBetCommand : ICommand
{
    public Guid SessionId { get; set; }
    public int BetPrice { get; set; }
}
