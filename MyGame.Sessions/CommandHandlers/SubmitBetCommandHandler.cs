using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SubmitBetCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameCoordinator gameCoordinator,
    IUserContext userContext) : ICommandHandler<SubmitBetCommand>
{
    public async ValueTask<Unit> Handle(SubmitBetCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null ||
            session.CurrentQuestion == null ||
            session.PausedAt != null ||
            session.UserMakingABet == null ||
            session.UserMakingABet != userContext.Id) return Unit.Value;

        var player = session.Players.First(x => x.Id == userContext.Id);
        if (command.IsFullSend)
        {
            if (player.CurrentScore < session.CurrentQuestion.Price && !player.MustMakeABet) return Unit.Value;

            player.BetPrice = Math.Max(session.CurrentQuestion.NextBetPrice, player.CurrentScore);
            player.IsFullSend = true;
            session.CurrentQuestion.Price = player.BetPrice.Value;
            session.Players.ForEach(x => x.MustFullSend = true);
        }
        else if (command.IsPass)
        {
            if (player.MustMakeABet) return Unit.Value;

            player.PassOnBet = true;
        }
        else
        {
            if (player.MustFullSend || command.Amount < session.CurrentQuestion.Price || command.Amount > player.CurrentScore && !player.MustMakeABet) return Unit.Value;

            player.BetPrice = command.Amount;
            session.CurrentQuestion.Price = command.Amount;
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
        if (usersWhoCanMakeABet.Count == 0 || usersWhoCanMakeABet.Count == 1 && session.Players.Where(x => x.Id != usersWhoCanMakeABet[0].Id).All(x => x.PassOnBet || x.BetPrice < usersWhoCanMakeABet[0].BetPrice))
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

        await gameCoordinator.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players,
            state.UserMakingABet,
            state.Timer,
            state.BetPrice,
            state.UserAnsweringQuestion
        });

        return Unit.Value;
    }
}
