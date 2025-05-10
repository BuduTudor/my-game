using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Sessions.Actions;
using MyGame.Sessions.Contracts.Configuration;

namespace MyGame.Sessions.Services;

internal class GameLogicBackgroundService(
    ILogger<GameLogicBackgroundService> logger,
    IGameSessionStorage gameSessionStorage,
    IServiceProvider serviceProvider,
    IOptions<SessionOptions> sessionOptions) : BackgroundService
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

        IGameAction[] actions = [
            new PresentingRoundAction(),
            new DisplaySponsoredQuestionAction(),
            new UserSelectingPlayerAction(),
            new SelectNextQuestionAction(),
            new SendCurrentQuestionAction(),
            new NextQuestionTransitionAction(),
            new RemoveRandomFinaleThemeAction(),
            new StartCollectingFinaleAnswersAction(),
            new StartCheckingFinaleAnswersAction(),
            new SubmitFinaleAnswerCorrectnessAction(),
            new SessionFinishedAction(),
            new SubmitPlayerBetAction(),
            new ShowmanDecidingAction(),
            new SubmitAnswerCorrectnessAction()
        ];

        while (!cancellationToken.IsCancellationRequested)
        {
            var sessions = gameSessionStorage.GetWorkerSessions(workerId);

            foreach (var session in sessions)
            {
                if (!session.IsStarted || session.PausedAt != null || session.FinishedOn != null) continue;

                if (session.Timer == null || (DateTime.UtcNow - session.Timer.StartedAt).TotalMilliseconds < session.Timer.TimeRemaining) continue;
                session.Timer = null;

                var action = actions.FirstOrDefault(x => x.CanBePerformed(session));
                if (action == null) continue;

                using var scope = serviceProvider.CreateScope();

                var gameCoordinator = scope.ServiceProvider.GetRequiredService<IGameCoordinator>();
                await action.ExecuteAsync(session, gameCoordinator);
            }
        }
    }
}
