using Mediator;
using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.GameLogicCommands;

public class SelectRandomEligiblePlayerCommand(Guid sessionId, Guid? excludedPlayer) : ICommand
{
    public Guid SessionId { get; } = sessionId;
    public Guid? ExcludedPlayer { get; } = excludedPlayer;
    private static readonly Random _random = new Random();

    public async Task Execute(GameSession session, MyGameContext context, IGameStateSender stateSender)
    {

    }
}
