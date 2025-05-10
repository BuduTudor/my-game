using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class SubmitBetCommand : ICommand
{
    public Guid SessionId { get; set; }
    public int Amount { get; set; }
    public bool IsPass { get; set; }
    public bool IsFullSend { get; set; }
}
