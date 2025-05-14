using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SetShowmanDecidingStateCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender) : ICommandHandler<SetShowmanDecidingStateCommand>
{
    public async ValueTask<Unit> Handle(SetShowmanDecidingStateCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return Unit.Value;
        
        session.ShowmanDeciding = true;
        session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.ShowmanDeciding,
            state.Timer
        });
        
        return Unit.Value;
    }
}