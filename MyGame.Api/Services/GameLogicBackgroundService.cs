namespace MyGame.Api.Services;

public class GameLogicBackgroundService : BackgroundService
{
    private readonly IGameCoordinator _gameCoordinator;

    public GameLogicBackgroundService(IGameCoordinator gameCoordinator)
    {
        _gameCoordinator = gameCoordinator;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await _gameCoordinator.ExecuteGameLogicAsync().ConfigureAwait(false);
            await Task.Delay(TimeSpan.FromMilliseconds(100)).ConfigureAwait(false);
        }
    }
}
