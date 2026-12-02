using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Sessions.Contracts.Configuration;

namespace MyGame.Sessions.Services;

internal class GameLogicBackgroundService(
    ILogger<GameLogicBackgroundService> logger,
    IGameSessionStorage gameSessionStorage,
    IOptions<SessionOptions> sessionOptions,
    ISessionMessageChannel sessionMessageChannel,
    ISessionEventsChannel sessionEventsChannel) : BackgroundService
{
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
                await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
                continue;
            }

            foreach (var session in sessions)
            {
                session.State.HandleTick(session);
                if (!session.HasUncommitedEvents()) continue;
                var events = session.GetUncommitedEvents().ToArray();
                await sessionEventsChannel.Add(new(session.Id, events), cancellationToken);
                await sessionMessageChannel.Add(new(session.Id, "GameState", session.GameState), cancellationToken);
            }
        }
    }
}
