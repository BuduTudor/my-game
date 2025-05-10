using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Operations;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SubmitFinaleBetCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameCoordinator gameCoordinator,
    IUserContext userContext) : ICommandHandler<SubmitFinaleBetCommand>
{
    public async ValueTask<Unit> Handle(SubmitFinaleBetCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null || session.PausedAt != null) return Unit.Value;

        var round = session.Rounds[session.CurrentRound - 1];
        if (!round.IsFinal) return Unit.Value;

        var player = session.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player == null || player.FinalRoundBet != null || player.CurrentScore <= 0) return Unit.Value;

        player.FinalRoundBet = command.BetPrice < 1 ? 1 : command.BetPrice > player.CurrentScore ? player.CurrentScore : command.BetPrice;
        player.BetHidden = true;
        session.RequiresSave = true;

        await gameCoordinator.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players
        });

        var eligiblePlayers = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).ToList();
        var submittedPlayers = eligiblePlayers.Where(x => x.FinalRoundBet != null && !x.IsDisconnected).ToList();
        if (eligiblePlayers.Count == submittedPlayers.Count)
        {
            await gameCoordinator.ExecuteOperationAsync(session.Id, new StartCollectingFinaleAnswersOperation());
        }

        return Unit.Value;
    }
}
