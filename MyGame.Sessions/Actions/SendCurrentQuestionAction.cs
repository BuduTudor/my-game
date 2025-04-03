using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

internal class SendCurrentQuestionAction : IGameAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.DisplayingSelectedQuestion;
    }

    public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
    {
        if (session.CurrentQuestion == null) return;

        session.DisplayingSelectedQuestion = false;

        var userId = session.LastQuestionSelectedBy;
        var (theme, question) = session.FindQuestion(session.CurrentQuestion.Id);
        var extraTime = session.CurrentQuestion.QuestionParts.Select(x => x.Length ?? 0).Sum();

        if (question.IsSecretQuestion && session.Players.Where(x => x.Id != userId && !x.IsDisconnected).Count() >= 1)
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToGiveSecretQuestionAway);
            session.UserSelectingPlayer = userId;
        }
        else if (question.IsAuction)
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
            session.UserMakingABet = userId;
            session.CurrentQuestion.NextBetPrice = session.CurrentQuestion.Price;
            var player = session.Players.First(x => x.Id == userId);
            player.MustMakeABet = true;
        }
        else if (question.IsSponsored)
        {
            session.DisplayingSponsoredMessage = true;
            session.Timer = new GameSessionTimer(3);
            session.UserAnsweringQuestion = userId;
        }
        else
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion + extraTime);
        }

        session.RequiresSave = true;

        await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Timer,
            state.CurrentQuestion,
            state.UserSelectingQuestion,
            state.UserSelectingPlayer,
            state.UserMakingABet,
            state.Players,
            state.BetPrice,
            state.UserAnsweringQuestion,
            state.DisplayingSponsoredMessage
        });
    }
}
