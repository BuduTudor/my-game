using MyGame.Api.DataAccess;
using MyGame.Api.Extensions;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class RemoveThemeOperation : IGameSessionOperation
    {
        public RemoveThemeOperation(Guid userId, Guid themeId)
        {
            UserId = userId;
            ThemeId = themeId;
        }

        public Guid UserId { get; }
        public Guid ThemeId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.PausedAt != null) return;

            if (session.UserRemovingTheme != UserId) return;

            var round = session.Rounds[session.CurrentRound - 1];
            var theme = round.Themes.FirstOrDefault(x => x.Id == ThemeId);
            if (!round.IsFinal || theme == null) return;

            var player = session.Players.FirstOrDefault(x => x.Id == UserId);
            if (player == null || player.CurrentScore <= 0) return;

            theme.IsRemoved = true;
            var availableThemes = round.Themes.Where(x => !x.IsRemoved).ToList();

            if (availableThemes.Count == 1)
            {
                session.UserRemovingTheme = null;
                session.CurrentQuestion = availableThemes[0].Questions[0].ToCurrentQuestion(availableThemes[0], UserId);
                session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
                session.BettingOnFinalRound = true;
            }
            else
            {
                var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).ToList();
                var playerIndex = players.IndexOf(player);
                var nextIndex = (playerIndex + 1) % players.Count;
                session.UserRemovingTheme = players[nextIndex].Id;
                session.Timer = new GameSessionTimer(session.Rules.TimeToSelectFinalTheme);
            }

            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.UserRemovingTheme,
                state.CurrentQuestion,
                state.Timer,
                state.BettingOnFinalRound,
                state.Round
            });
        }
    }
}
