using MyGame.Api.Commands;
using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SubmitBetOperation : IGameSessionOperation
    {
        public SubmitBetOperation(GameSessionBetCommand command)
        {
            Command = command;
        }

        public GameSessionBetCommand Command { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.CurrentQuestion == null || session.PausedAt != null) return;

            if (session.UserMakingABet == null || session.UserMakingABet != Command.UserId) return;

            var player = session.Players.First(x => x.Id == Command.UserId);
            if (player.MustMakeABet && Command.IsPass) return;

            if (Command.IsFullSend)
            {
                if (player.CurrentScore < session.CurrentQuestion.Price && !player.MustMakeABet) return;

                player.BetPrice = player.CurrentScore;
                player.IsFullSend = true;
                session.CurrentQuestion.Price = player.MustMakeABet && player.CurrentScore < session.CurrentQuestion.NextBetPrice
                    ? session.CurrentQuestion.NextBetPrice
                    : player.CurrentScore;
            }
            else if (Command.IsPass)
            {
                player.PassOnBet = true;
            }
            else
            {
                if ((Command.Amount < session.CurrentQuestion.Price || Command.Amount > player.CurrentScore) && !player.MustMakeABet) return;

                player.BetPrice = Command.Amount;
                session.CurrentQuestion.Price = Command.Amount;
            }

            player.MustMakeABet = false;
            session.CurrentQuestion.NextBetPrice = session.CurrentQuestion.Price + 100;

            var usersWhoCanMakeABet = session.Players.Where(x => !x.IsDisconnected && x.CurrentScore >= session.CurrentQuestion.NextBetPrice && !x.PassOnBet).Select(x => x.Id).ToList();
            if (usersWhoCanMakeABet.Count == 0 || (usersWhoCanMakeABet.Count == 1 && (Command.IsPass || usersWhoCanMakeABet[0] == Command.UserId)))
            {
                var maxBet = session.Players.Where(x => x.BetPrice != null && !x.IsDisconnected).Max(x => x.BetPrice);
                var userMakingABet = session.Players.First(x => x.BetPrice == maxBet);

                session.UserMakingABet = null;
                session.Players.ForEach(x =>
                {
                    if (x.Id != userMakingABet.Id)
                    {
                        x.BetPrice = null;
                        x.IsFullSend = false;
                        x.MustMakeABet = false;
                    }
                });
                session.UserAnsweringQuestion = userMakingABet.Id;
            }
            else
            {
                var index = usersWhoCanMakeABet.IndexOf(session.UserMakingABet.Value);
                session.UserMakingABet = usersWhoCanMakeABet[(index + 1) % usersWhoCanMakeABet.Count];
            }

            session.Timer = session.UserMakingABet == null
                ? new GameSessionTimer(session.Rules.TimeToAnswerQuestion)
                : new GameSessionTimer(session.Rules.TimeToMakeABet);
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Players,
                state.UserMakingABet,
                state.Timer,
                state.BetPrice,
                state.UserAnsweringQuestion
            });
        }
    }
}
