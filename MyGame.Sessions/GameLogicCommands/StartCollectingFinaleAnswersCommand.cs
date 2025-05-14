using Mediator;
using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.GameLogicCommands;

public class StartCollectingFinaleAnswersCommand(Guid sessionId) : ICommand
{
    public Guid SessionId { get; } = sessionId;

    public async Task Execute(GameSession session, MyGameContext context, IGameStateSender stateSender)
    {

    }
}
