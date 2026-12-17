using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyGame.Database;
using System.Text.Json;
using MyGame.Database.Entities;

namespace MyGame.Sessions.Services;

internal class GameSessionDatabasePersistenceService(
    ILogger<GameSessionDatabasePersistenceService> logger,
    IDbContextFactory<MyGameContext> myGameContextFactory,
    IGameSessionStorage gameSessionStorage,
    ISessionEventsChannel sessionEventsChannel) : BackgroundService
{
    private static readonly TimeSpan IdleEvictionThreshold = TimeSpan.FromMinutes(60);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            while (await sessionEventsChannel.ChannelReader.WaitToReadAsync(stoppingToken))
            {
                while (sessionEventsChannel.ChannelReader.TryRead(out var eventsBatch))
                {
                    await SaveSessionChangesAsync(eventsBatch, stoppingToken);
                }
            }
        }
    }
    
    private async Task SaveSessionChangesAsync(SessionEventsBatch eventsBatch, CancellationToken cancellationToken)
    {
        try
        {
            await using var context = await myGameContextFactory.CreateDbContextAsync(cancellationToken);

            await context.Sessions
                .Where(x => x.Id == eventsBatch.SessionId)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(y => y.FinishedAt, eventsBatch.IsFinished ? eventsBatch.LastEventOccurredAt : null)
                    .SetProperty(y => y.CurrentRound, eventsBatch.CurrentRound)
                    .SetProperty(y => y.MaximumNumberOfPlayers, eventsBatch.MaximumNumberOfPlayers), cancellationToken);
            await context.SessionState
                .Where(x => x.SessionId == eventsBatch.SessionId)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(y => y.Json, eventsBatch.GameStateJson)
                    .SetProperty(y => y.Name, eventsBatch.StateName), cancellationToken);

            foreach (var @event in eventsBatch.Events)
            {
                context.SessionEvents.Add(new SessionEventEntity
                {
                    Id = @event.Id,
                    SessionId = eventsBatch.SessionId,
                    Name = @event.GetType().Name,
                    Data = JsonSerializer.Serialize(@event),
                    CreatedAt = @event.CreatedAt
                });
            }
            
            await context.SaveChangesAsync(cancellationToken);
            
            if (eventsBatch.IsFinished ||
                eventsBatch.LastEventOccurredAt.HasValue &&
                DateTimeOffset.UtcNow - eventsBatch.LastEventOccurredAt.Value > IdleEvictionThreshold)
            {
                gameSessionStorage.Delete(eventsBatch.SessionId);
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to save session {Id} changes", eventsBatch.SessionId);
        }
    }
}
