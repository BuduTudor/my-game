using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SubmitAnswerCorrectnessOperation : IGameSessionOperation
    {
        public SubmitAnswerCorrectnessOperation(Guid userId, bool value)
        {
            UserId = userId;
            Value = value;
        }

        public Guid UserId { get; }
        public bool Value { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.CurrentQuestion == null || session.Showman.Id != UserId || session.PausedAt != null) return;

            if (session.IsFinalRound)
            {
                await HandleFinaleQuestion(session, coordinator);
                return;
            }

            session.Players.ForEach(x =>
            {
                x.BetPrice = null;
                x.IsFullSend = false;
                x.MustFullSend = false;
                x.MustMakeABet = false;
                x.PassOnBet = false;
            });

            if (session.UserAnsweringQuestion == null)
            {
                await HandleNoPlayerAnsweringTheQuestion(session, coordinator);
                return;
            }

            await HandlePlayerAnsweringQuestion(session, coordinator);
        }

        private async Task HandleFinaleQuestion(GameSession session, IGameCoordinator coordinator)
        {
            if (session.UserAwaitingFinaleDecision == null) return;

            var playerWaitingDecision = session.Players.First(x => x.Id == session.UserAwaitingFinaleDecision.Value);
            var betValue = playerWaitingDecision.FinalRoundBet != null ? playerWaitingDecision.FinalRoundBet.Value : playerWaitingDecision.CurrentScore;
            playerWaitingDecision.CurrentScore += Value ? betValue : -betValue;
            playerWaitingDecision.DecisionTakenInFinale = true;
            playerWaitingDecision.BetHidden = false;
            session.UserAwaitingFinaleDecision = session.GetNextFinaleUser();
            session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);

            if (session.UserAwaitingFinaleDecision == null)
            {
                session.DisplayingCorrectAnswer = true;
                session.Timer = new GameSessionTimer(10 + (session.CurrentQuestion?.AnswerParts.Select(x => x.Length).Sum() ?? 0));
            }

            session.RequiresSave = true;
            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Timer,
                state.DisplayingCorrectAnswer,
                state.UserAwaitingFinaleDecision,
                state.Players
            });
        }

        private async Task HandleNoPlayerAnsweringTheQuestion(GameSession session, IGameCoordinator coordinator)
        {
            session.MarkCurrentQuestionAsComplete();

            session.UserSelectingQuestion = session.LastQuestionSelectedBy;
            session.Timer = new GameSessionTimer(5 + (session.CurrentQuestion?.AnswerParts.Select(x => x.Length).Sum() ?? 0));
            session.DisplayingCorrectAnswer = true;
            session.WrongAnswers.Clear();
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.UserAnsweringQuestion,
                state.UserSelectingQuestion,
                state.Timer,
                state.Round,
                state.DisplayingCorrectAnswer
            });
        }

        private async Task HandlePlayerAnsweringQuestion(GameSession session, IGameCoordinator coordinator)
        {
            if (!Value) session.WrongAnswers.Add(session.UserAnsweringQuestion.Value);

            var player = session.Players.First(x => x.Id == session.UserAnsweringQuestion.Value);
            player.CurrentScore += Value ? session.CurrentQuestion.Price : (session.Rules.NoPenaltyForWrongAnswer || session.CurrentQuestion.IsSponsored ? 0 : -session.CurrentQuestion.Price);

            session.ShowmanDeciding = false;
            session.Timer = session.PreviousTimer;
            session.Timer?.Unpause();
            session.PreviousTimer = null;

            if (Value || session.CurrentQuestion.IsSecretQuestion || session.CurrentQuestion.IsAuction || session.WrongAnswers.Count == session.Players.Count || session.CurrentQuestion.IsSponsored)
            {
                session.MarkCurrentQuestionAsComplete();
                session.UserSelectingQuestion = Value ? session.UserAnsweringQuestion : session.LastQuestionSelectedBy;
                session.WrongAnswers.Clear();
                session.Timer = new GameSessionTimer(5 + (session.CurrentQuestion?.AnswerParts.Select(x => x.Length).Sum() ?? 0));
                session.DisplayingCorrectAnswer = true;
            }

            session.UserAnsweringQuestion = null;
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Players,
                state.ShowmanDeciding,
                state.Timer,
                state.UserSelectingQuestion,
                state.UserAnsweringQuestion,
                state.Round,
                state.DisplayingCorrectAnswer
            });
        }
    }
}
