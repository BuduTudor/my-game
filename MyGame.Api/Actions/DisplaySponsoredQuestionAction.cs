using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class DisplaySponsoredQuestionAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.DisplayingSponsoredMessage;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            var extraTime = session.CurrentQuestion?.QuestionParts.Select(x => x.Length ?? 0).Sum() ?? 0;

            session.DisplayingSponsoredMessage = false;
            session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion + extraTime);
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.DisplayingSponsoredMessage,
                state.Timer
            });
        }
    }
}
