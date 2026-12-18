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
    private const int SaveAttempts = 3;

    private static readonly TimeSpan SaveRetryDelay = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan IdleEvictionThreshold = TimeSpan.FromMinutes(60);
    private static readonly TimeSpan IdleEvictionCheckInterval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var persistenceTask = ConsumeSessionEventsAsync(stoppingToken);
        var evictionTask = EvictIdleSessionsAsync(stoppingToken);

        await Task.WhenAll(persistenceTask, evictionTask);
    }

    private async Task ConsumeSessionEventsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            while (await sessionEventsChannel.ChannelReader.WaitToReadAsync(cancellationToken))
            {
                while (sessionEventsChannel.ChannelReader.TryRead(out var eventsBatch))
                {
                    await SaveSessionChangesAsync(eventsBatch, cancellationToken);
                }
            }
        }
    }

    private async Task EvictIdleSessionsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await Task.Delay(IdleEvictionCheckInterval, cancellationToken);

            var now = DateTimeOffset.UtcNow;
            foreach (var session in gameSessionStorage.GetAll())
            {
                if (session.GameState.LastEventOccurredAt is { } lastEventAt &&
                    now - lastEventAt > IdleEvictionThreshold)
                {
                    gameSessionStorage.Delete(session.Id);
                }
            }
        }
    }

    private async Task SaveSessionChangesAsync(SessionEventsBatch eventsBatch, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; ++attempt)
        {
            try
            {
                await SaveBatchAsync(eventsBatch, cancellationToken);

                if (eventsBatch.IsFinished)
                    gameSessionStorage.Delete(eventsBatch.SessionId);

                return;
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception e) when (attempt < SaveAttempts)
            {
                logger.LogWarning(e, "Failed to save session {Id} changes, attempt {Attempt} of {SaveAttempts}",
                    eventsBatch.SessionId, attempt, SaveAttempts);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Failed to save session {Id} changes after {SaveAttempts} attempts, dropping the batch",
                    eventsBatch.SessionId, SaveAttempts);
                return;
            }

            try
            {
                await Task.Delay(SaveRetryDelay, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task SaveBatchAsync(SessionEventsBatch eventsBatch, CancellationToken cancellationToken)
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
    }
}
