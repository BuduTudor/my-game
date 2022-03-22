using MyGame.Api.Commands;
using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SubmitFinaleAnswerOperation : IGameSessionOperation
    {
        public SubmitFinaleAnswerOperation(GameSessionFinaleAnswerCommand command)
        {
            Command = command;
        }

        public GameSessionFinaleAnswerCommand Command { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.PausedAt != null) return;

            var round = session.Rounds[session.CurrentRound - 1];
            if (!round.IsFinal) return;

            var player = session.Players.FirstOrDefault(x => x.Id == Command.UserId);
            if (player == null || !string.IsNullOrEmpty(player.FinalRoundAnswer) || player.CurrentScore <= 0) return;

            player.FinalRoundAnswer = Command.Answer;
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Players
            });

            var eligiblePlayers = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).ToList();
            var submittedPlayers = eligiblePlayers.Where(x => !string.IsNullOrEmpty(x.FinalRoundAnswer) && !x.IsDisconnected).ToList();

            if (eligiblePlayers.Count == submittedPlayers.Count)
            {
                await coordinator.ExecuteOperationAsync(session.Id, new StartCheckingFinaleAnswersOperation());
            }
        }
    }
}
