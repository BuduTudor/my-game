using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class AddPlayerCommand(Guid sessionId) : BaseSessionCommand(sessionId), ICommand;