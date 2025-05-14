using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class StartPresentingRoundCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender) : ICommandHandler<StartPresentingRoundCommand>
{
    public async ValueTask<Unit> Handle(StartPresentingRoundCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return Unit.Value;
        
        session.PresentingRound = false;
        if (session.IsFinalRound)
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToSelectFinalTheme);
        }
        else if (session.UserSelectingQuestion == null)
        {
            session.UserSelectingPlayer = session.Showman.Id;
            session.Timer = new GameSessionTimer(session.Rules.TimeToGiveSecretQuestionAway);
        }
        else
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
        }
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.PresentingRound,
            state.UserSelectingPlayer,
            state.UserSelectingQuestion,
            state.Timer
        });
        
        return Unit.Value;
    }
}