using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Extensions;
using MyGame.Sessions.Operations;
using System.Text.Json;

namespace MyGame.Sessions.Services;

internal class GameCoordinator : IGameCoordinator
{
    private readonly MyGameContext _myGameContext;
    private readonly ILogger<GameCoordinator> _logger;
    private readonly ISessionMessageChannel _sessionMessageChannel;
    private readonly IGameSessionStorage _gameSessionStorage;
    private readonly IMediator _mediator;

    public GameCoordinator(
        MyGameContext myGameContext,
        ILogger<GameCoordinator> logger,
        ISessionMessageChannel sessionMessageChannel,
        IGameSessionStorage gameSessionStorage,
        IMediator mediator)
    {
        _myGameContext = myGameContext;
        _logger = logger;
        _sessionMessageChannel = sessionMessageChannel;
        _gameSessionStorage = gameSessionStorage;
        _mediator = mediator;
    }

    public async Task ExecuteOperationAsync(Guid sessionId, IGameSessionOperation operation)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        try
        {
            await operation.Execute(session, _myGameContext, this);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while running the operation");
        }
    }

    public async Task DisconnectUserAsync(Guid userId)
    {
        var sessionIds = await _myGameContext
            .Sessions
            .Where(x => x.FinishedOn == null)
            .Where(x => x.ShowmanId == userId || x.Players.Any(y => y.Id == userId))
            .Select(x => x.Id)
            .ToListAsync();

        foreach (var sessionId in sessionIds)
        {
            var session = _gameSessionStorage.Get(sessionId);
            if (session == null) continue;

            var player = session.Players.FirstOrDefault(x => x.Id == userId);
            if (player != null)
            {
                player.IsDisconnected = true;
            }

            if (session.Showman.Id == userId)
            {
                session.Showman.IsDisconnected = true;
            }
            session.RequiresSave = true;

            await SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Players,
                state.Showman
            });
        }
    }

    public async Task SendGameStateAsync(Guid sessionId)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        var state = session.ToGameState();
        await _sessionMessageChannel.Add(new(sessionId, "GameState", state));
    }

    public async Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        var state = session.ToGameState();
        var update = selector(state);

        await _sessionMessageChannel.Add(new(sessionId, "PartialUpdate", update));
    }

    private async Task<GameSession?> LoadGameSessionAsync(Guid sessionId)
    {
        var gameSession = _gameSessionStorage.Get(sessionId);
        if (gameSession != null) return gameSession;

        var session = await _myGameContext
            .Sessions
            .Include(x => x.State)
            .FirstOrDefaultAsync(x => x.Id == sessionId);

        if (session == null) return null;

        gameSession = JsonSerializer.Deserialize<GameSession>(session.State.StateJson);
        _gameSessionStorage.Add(gameSession!);

        return gameSession;
    }

    public async Task SendMessageToSession(Guid sessionId, string methodName, object value)
    {
        await _sessionMessageChannel.Add(new(sessionId, methodName, value));
    }

    public async Task ExecuteCommandAsync(ICommand command)
    {
        await _mediator.Send(command);
    }
}
