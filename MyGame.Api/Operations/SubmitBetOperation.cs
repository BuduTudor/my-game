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
            if (Command.IsFullSend)
            {
                if (player.CurrentScore < session.CurrentQuestion.Price && !player.MustMakeABet) return;

                player.BetPrice = Math.Max(session.CurrentQuestion.NextBetPrice, player.CurrentScore);
                player.IsFullSend = true;
                session.CurrentQuestion.Price = player.BetPrice.Value;
                session.Players.ForEach(x => x.MustFullSend = true);
            }
            else if (Command.IsPass)
            {
                if (player.MustMakeABet) return;

                player.PassOnBet = true;
            }
            else
            {
                if (player.MustFullSend || Command.Amount < session.CurrentQuestion.Price || (Command.Amount > player.CurrentScore && !player.MustMakeABet)) return;

                player.BetPrice = Command.Amount;
                session.CurrentQuestion.Price = Command.Amount;
            }

            player.MustMakeABet = false;
            session.CurrentQuestion.NextBetPrice = session.CurrentQuestion.Price + 100;

            var usersWhoCanMakeABet = session
                .Players
                .Where(x => !x.IsDisconnected)
                .Where(x => !x.IsFullSend)
                .Where(x => !x.PassOnBet)
                .Where(x => x.CurrentScore >= session.CurrentQuestion.NextBetPrice)
                .ToList();
            if (!usersWhoCanMakeABet.Any() || (usersWhoCanMakeABet.Count == 1 && session.Players.Where(x => x.Id != usersWhoCanMakeABet[0].Id).All(x => x.PassOnBet || x.BetPrice < usersWhoCanMakeABet[0].BetPrice)))
            {
                var maxBet = session.Players.Where(x => !x.IsDisconnected && x.BetPrice != null).Max(x => x.BetPrice);
                var playerWithTheBiggestBet = session.Players.First(x => x.BetPrice == maxBet);

                session.UserMakingABet = null;
                session.Players.ForEach(x =>
                {
                    if (x.Id != playerWithTheBiggestBet.Id)
                    {
                        x.BetPrice = null;
                        x.IsFullSend = false;
                        x.MustMakeABet = false;
                        x.MustFullSend = false;
                        x.PassOnBet = false;
                    }
                });
                session.UserAnsweringQuestion = playerWithTheBiggestBet.Id;
            }
            else
            {
                var playerIndex = session.Players.IndexOf(player);
                var indexMapping = usersWhoCanMakeABet.Select(x => session.Players.IndexOf(x)).ToList();
                var nextPlayerIndex = 0;
                for (var i = 0; i < indexMapping.Count; ++i)
                {
                    if (indexMapping[i] > playerIndex)
                    {
                        nextPlayerIndex = i;
                        break;
                    }
                }

                session.UserMakingABet = usersWhoCanMakeABet[nextPlayerIndex].Id;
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
