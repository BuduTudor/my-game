using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class DisconnectUserCommand(Guid userId) : ICommand
{
    public Guid UserId { get; } = userId;
}