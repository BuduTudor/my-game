using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Operations;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

internal class RemoveRandomFinaleThemeAction : IGameAction
{
    private static readonly Random _random = new Random();

    public bool CanBePerformed(GameSession session)
    {
        return session.IsFinalRound && session.UserRemovingTheme != null;
    }

    public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
    {
        var themes = session.Rounds[session.CurrentRound - 1].Themes.Where(x => !x.IsRemoved).ToList();
        var theme = themes[_random.Next(themes.Count)];
        await coordinator
            .ExecuteOperationAsync(session.Id, new RemoveThemeOperation(session.UserRemovingTheme ?? session.Showman.Id, theme.Id));
    }
}
