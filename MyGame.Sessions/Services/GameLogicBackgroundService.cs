using Mediator;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGame.Sessions.Actions;
using MyGame.Sessions.Contracts.Configuration;

namespace MyGame.Sessions.Services;

internal class GameLogicBackgroundService(
    ILogger<GameLogicBackgroundService> logger,
    IGameSessionStorage gameSessionStorage,
    IMediator mediator,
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

        IGameLogicAction[] actions = [
            new PresentingRoundLogicAction(),
            new DisplaySponsoredQuestionLogicAction(),
            new UserSelectingPlayerLogicAction(),
            new SelectNextQuestionLogicAction(),
            new SendCurrentQuestionLogicAction(),
            new NextQuestionTransitionLogicAction(),
            new RemoveRandomFinaleThemeLogicAction(),
            new StartCollectingFinaleAnswersLogicAction(),
            new StartCheckingFinaleAnswersLogicAction(),
            new SubmitFinaleAnswerCorrectnessLogicAction(),
            new SessionFinishedLogicAction(),
            new SubmitPlayerBetLogicAction(),
            new ShowmanDecidingLogicAction(),
            new SubmitAnswerCorrectnessLogicAction()
        ];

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
                if (!session.IsStarted || session.PausedAt != null || session.FinishedOn != null) continue;

                if (session.Timer == null || (DateTime.UtcNow - session.Timer.StartedAt).TotalMilliseconds < session.Timer.TimeRemaining) continue;
                session.Timer = null;

                var action = actions.FirstOrDefault(x => x.CanBePerformed(session));
                if (action == null) continue;

                await action.ExecuteAsync(mediator, session, cancellationToken);
            }
        }
    }
}
