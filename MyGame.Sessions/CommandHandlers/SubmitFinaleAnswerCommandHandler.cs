using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SubmitFinaleAnswerCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext,
    IMediator mediator) : ICommandHandler<SubmitFinaleAnswerCommand>
{
    public async ValueTask<Unit> Handle(SubmitFinaleAnswerCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);

        if (session == null || session.PausedAt != null) return Unit.Value;

        var round = session.Rounds[session.CurrentRound - 1];
        if (!round.IsFinal) return Unit.Value;

        var player = session.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player == null || !string.IsNullOrEmpty(player.FinalRoundAnswer) || player.CurrentScore <= 0) return Unit.Value;

        player.FinalRoundAnswer = command.Answer;
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players
        });

        var eligiblePlayers = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).ToList();
        var submittedPlayers = eligiblePlayers.Where(x => !string.IsNullOrEmpty(x.FinalRoundAnswer) && !x.IsDisconnected).ToList();

        if (eligiblePlayers.Count == submittedPlayers.Count)
        {
            await mediator.Send(new StartCheckingFinaleAnswersCommand(session.Id), cancellationToken);
        }

        return Unit.Value;
    }
}
