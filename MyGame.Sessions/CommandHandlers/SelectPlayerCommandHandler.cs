using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SelectPlayerCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<SelectPlayerCommand>
{
    public async ValueTask<Unit> Handle(SelectPlayerCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null ||
            session.UserSelectingPlayer != userContext.Id ||
            session.Showman.Id == command.PlayerId) return Unit.Value;
        
        var targetPlayer = session.Players.FirstOrDefault(x => x.Id == command.PlayerId);
        if (targetPlayer == null || targetPlayer.IsDisconnected) return Unit.Value;

        session.UserSelectingPlayer = null;
        if (session.CurrentQuestion?.IsSecretQuestion ?? false)
        {
            session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
            session.UserAnsweringQuestion = command.PlayerId;
            session.LastQuestionSelectedBy = command.PlayerId;
        }
        else
        {
            session.UserSelectingQuestion = command.PlayerId;
            session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
        }

        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.UserSelectingPlayer,
            state.UserSelectingQuestion,
            state.UserAnsweringQuestion,
            state.Timer
        });
        
        return Unit.Value;
    }
}