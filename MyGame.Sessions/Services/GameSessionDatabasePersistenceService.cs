using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using System.Text.Json;
using MyGame.Database.Entities;
using MyGame.Sessions.Core;

namespace MyGame.Sessions.Services;

internal class GameSessionDatabasePersistenceService(
    ILogger<GameSessionDatabasePersistenceService> logger,
    IDbContextFactory<MyGameContext> myGameContextFactory,
    IGameSessionStorage gameSessionStorage,
    ISessionEventsChannel sessionEventsChannel) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            while (await sessionEventsChannel.ChannelReader.WaitToReadAsync(stoppingToken))
            {
                while (sessionEventsChannel.ChannelReader.TryRead(out var eventsBatch))
                {
                    var session = gameSessionStorage.Get(eventsBatch.SessionId);
                    if (session == null) continue;

                    await SaveSessionChangesAsync(session, eventsBatch, stoppingToken);
                }
            }
        }
    }
    
    private async Task SaveSessionChangesAsync(Session session, SessionEventsBatch eventsBatch, CancellationToken cancellationToken)
    {
        try
        {
            await using var context = await myGameContextFactory.CreateDbContextAsync(cancellationToken);

            await context.Sessions
                .Where(x => x.Id == session.Id)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(y => y.FinishedAt, session.GameState.RunningState == SessionRunningState.Finished
                        ? session.GameState.LastEventOccurredAt
                        : null)
                    .SetProperty(y => y.CurrentRound, session.GameState.CurrentRound), cancellationToken);
            await context.SessionState
                .Where(x => x.SessionId == session.Id)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(y => y.Json, JsonSerializer.Serialize(session.GameState))
                    .SetProperty(y => y.Name, session.GameState.GetType().Name), cancellationToken);

            foreach (var @event in eventsBatch.Events)
            {
                context.SessionEvents.Add(new SessionEventEntity
                {
                    Id = @event.Id,
                    SessionId = session.Id,
                    Name = @event.GetType().Name,
                    Data = JsonSerializer.Serialize(@event)
                });
            }
            
            await context.SaveChangesAsync(cancellationToken);
            
            if (session.GameState.RunningState == SessionRunningState.Finished ||
                DateTimeOffset.UtcNow - session.GameState.LastEventOccurredAt > TimeSpan.FromMinutes(60))
            {
                gameSessionStorage.Delete(session.Id);
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to save session {Id} changes", session.Id);
        }
    }
}
