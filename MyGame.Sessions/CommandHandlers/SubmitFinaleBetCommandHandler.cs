using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SubmitFinaleBetCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext,
    IMediator mediator) : ICommandHandler<SubmitFinaleBetCommand>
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

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players
        });

        var eligiblePlayers = session.Players.Where(x => x is { CurrentScore: > 0, IsDisconnected: false }).ToList();
        var submittedPlayers = eligiblePlayers.Where(x => x is { FinalRoundBet: not null, IsDisconnected: false }).ToList();
        if (eligiblePlayers.Count == submittedPlayers.Count)
        {
            await mediator.Send(new StartCollectingFinaleAnswersCommand(session.Id), cancellationToken);
        }

        return Unit.Value;
    }
}
