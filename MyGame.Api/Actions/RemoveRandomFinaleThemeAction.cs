using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class RemoveRandomFinaleThemeAction : IGameAction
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
            await coordinator.ExecuteOperationAsync(session.Id, new RemoveThemeOperation(session.UserRemovingTheme ?? session.Showman.Id, theme.Id));
        }
    }
}
