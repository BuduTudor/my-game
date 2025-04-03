using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

internal class DisplaySponsoredQuestionAction : IGameAction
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
