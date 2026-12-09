using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class CreateGameSessionCommand : ICommand<Guid>
{
    public required string Name { get; set; }
    public int MaximumNumberOfPlayers { get; set; }
    public Guid PackageId { get; set; }
}
