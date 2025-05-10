using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class ChangePlayerScoreCommand : ICommand
{
    public Guid SessionId { get; set; }
    public Guid PlayerId { get; set; }
    public int Score { get; set; }
}
