using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SelectPlayerOperation : IGameSessionOperation
    {
        public SelectPlayerOperation(Guid userId, Guid playerId)
        {
            UserId = userId;
            PlayerId = playerId;
        }

        public Guid UserId { get; }
        public Guid PlayerId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.Showman.Id == PlayerId) return;

            if (session.UserSelectingPlayer != UserId) return;

            var targetPlayer = session.Players.FirstOrDefault(x => x.Id == PlayerId);
            if (targetPlayer == null || targetPlayer.IsDisconnected) return;

            session.UserSelectingPlayer = null;
            if (session.CurrentQuestion?.IsSecretQuesiton ?? false)
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
                session.UserAnsweringQuestion = PlayerId;
                session.LastQuestionSelectedBy = PlayerId;
            }
            else
            {
                session.UserSelectingQuestion = PlayerId;
                session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
            }

            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.UserSelectingPlayer,
                state.UserSelectingQuestion,
                state.UserAnsweringQuestion,
                state.Timer
            });
        }
    }
}
