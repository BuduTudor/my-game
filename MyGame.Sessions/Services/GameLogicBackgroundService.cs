using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Sessions.Contracts.Configuration;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Core;
using MyGame.Sessions.Hubs;

namespace MyGame.Sessions.Services;

internal class GameLogicBackgroundService(
    ILogger<GameLogicBackgroundService> logger,
    IGameSessionStorage gameSessionStorage,
    IOptions<SessionOptions> sessionOptions,
    ISessionMessageChannel sessionMessageChannel,
    ISessionEventsChannel sessionEventsChannel,
    TimeProvider timeProvider) : BackgroundService
{
    private const int CommandLatencyCapMilliseconds = 100;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false
    };

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var tasks = new Task[sessionOptions.Value.SessionHandlersCount];
        for (var i = 0; i < tasks.Length; ++i)
        {
            var index = i;

            tasks[index] = Task.Run(() => StartWorkerAsync(index, stoppingToken), stoppingToken);
        }

        await Task.WhenAll(tasks);
    }

    private async Task StartWorkerAsync(int workerId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Started game logic worker {@Id}", workerId);

        while (!cancellationToken.IsCancellationRequested)
        {
            var sessions = gameSessionStorage.GetWorkerSessions(workerId).ToArray();
            if (sessions.Length == 0)
            {
                await Task.Delay(500, cancellationToken);
                continue;
            }

            var deadline = timeProvider.GetUtcNow().AddMilliseconds(CommandLatencyCapMilliseconds);

            foreach (var session in sessions)
            {
                if (gameSessionStorage.Get(session.Id) is null) continue;

                while (session.Commands.Reader.TryRead(out var envelope))
                {
                    try
                    {
                        var result = session.State.HandleCommand(session, envelope.Command, envelope.User);
                        envelope.Response?.TrySetResult(result);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Failed to handle command {Command} for session {SessionId}",
                            envelope.Command.GetType().Name, session.Id);
                        envelope.Response?.TrySetException(ex);
                    }
                }

                session.State.HandleTick(session);

                if (session.HasUncommittedEvents())
                {
                    var events = session.GetUncommittedEvents().ToArray();
                    var serializedState = JsonSerializer.Serialize(session.GameState, JsonOptions);
                    var clonedState = JsonSerializer.Deserialize<SessionGameState>(serializedState)!;
                    await sessionEventsChannel.Add(new SessionEventsBatch(
                        session.Id,
                        events,
                        serializedState,
                        session.State.GetType().GetStateName(),
                        session.GameState.CurrentRound,
                        session.GameState.MaximumNumberOfPlayers,
                        session.GameState.LastEventOccurredAt,
                        session.GameState.RunningState == SessionRunningState.Finished), cancellationToken);
                    await sessionMessageChannel.Add(new SessionHubMessage(session.Id, "GameState", clonedState), cancellationToken);
                }
                
                var timer = session.GameState.Timer;
                if (timer is { PausedAt: null, RemainingDuration: > 0 })
                {
                    var expiry = timer.StartedAt.AddMilliseconds(timer.RemainingDuration);
                    if (expiry > timeProvider.GetUtcNow() && expiry < deadline) deadline = expiry;
                }
            }

            var delay = deadline - timeProvider.GetUtcNow();
            if (delay > TimeSpan.Zero)
                await Task.Delay(delay, cancellationToken);
        }
    }
}
