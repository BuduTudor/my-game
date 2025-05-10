using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Database;
using MyGame.Sessions.Contracts.Configuration;
using MyGame.Sessions.Contracts.Models;
using System.Text.Json;

namespace MyGame.Sessions.Services;

internal class GameSessionDatabasePersistanceService(
    ILogger<GameSessionDatabasePersistanceService> logger,
    IServiceProvider serviceProvider,
    IGameSessionStorage gameSessionStorage,
    IOptions<SessionOptions> sessionOptions) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        List<GameSession> sessionsToRemove = [];

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceProvider.CreateScope();
            var myGameContext = scope.ServiceProvider.GetRequiredService<MyGameContext>();

            for (var i = 0; i < sessionOptions.Value.SessionHandlersCount; ++i)
            {
                foreach (var session in gameSessionStorage.GetWorkerSessions(i))
                {
                    if (!session.RequiresSave) continue;

                    await SaveSessionAsync(myGameContext, session, stoppingToken);

                    if (session.FinishedOn != null || (DateTime.UtcNow - session.LastSavedOn).TotalMinutes > 60)
                    {
                        sessionsToRemove.Add(session);
                    }
                }
            }

            foreach (var session in sessionsToRemove)
            {
                gameSessionStorage.Delete(session.Id);
            }

            sessionsToRemove.Clear();

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task SaveSessionAsync(MyGameContext myGameContext, GameSession session, CancellationToken cancellationToken)
    {
        try
        {
            session.RequiresSave = false;
            session.LastSavedOn = DateTime.UtcNow;

            var entity = await myGameContext
                .Sessions
                .Include(x => x.State)
                .Include(x => x.Players)
                .Where(x => x.Id == session.Id)
                .FirstOrDefaultAsync(cancellationToken);
            if (entity == null) return;

            entity.FinishedOn = session.FinishedOn;
            entity.State.StateJson = JsonSerializer.Serialize(session);

            foreach (var player in session.Players)
            {
                if (!entity.Players.Any(x => x.Id == player.Id))
                {
                    var user = await myGameContext.Users.Where(x => x.Id == player.Id).FirstOrDefaultAsync(cancellationToken);
                    if (user == null) continue;
                    entity.Players.Add(user);
                }
            }

            entity.CurrentRound = session.CurrentRound;

            await myGameContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while saving session {@Id}", session.Id);
        }
    }
}
