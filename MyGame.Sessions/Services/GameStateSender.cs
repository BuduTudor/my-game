using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Extensions;
using System.Text.Json;

namespace MyGame.Sessions.Services;

internal class GameStateSender(
    MyGameContext myGameContext,
    ISessionMessageChannel sessionMessageChannel,
    IGameSessionStorage gameSessionStorage)
    : IGameStateSender
{
    public async Task SendGameStateAsync(Guid sessionId)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        var state = session.ToGameState();
        await sessionMessageChannel.Add(new(sessionId, "GameState", state));
    }

    public async Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        var state = session.ToGameState();
        var update = selector(state);

        await sessionMessageChannel.Add(new(sessionId, "PartialUpdate", update));
    }

    private async Task<GameSession?> LoadGameSessionAsync(Guid sessionId)
    {
        var gameSession = gameSessionStorage.Get(sessionId);
        if (gameSession != null) return gameSession;

        var session = await myGameContext
            .Sessions
            .Include(x => x.State)
            .FirstOrDefaultAsync(x => x.Id == sessionId);

        if (session == null) return null;

        gameSession = JsonSerializer.Deserialize<GameSession>(session.State.StateJson);
        gameSessionStorage.Add(gameSession!);

        return gameSession;
    }
}
