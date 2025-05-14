using Mediator;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SendSessionFinishedCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender) : ICommandHandler<SendSessionFinishedCommand>
{
    public async ValueTask<Unit> Handle(SendSessionFinishedCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return Unit.Value;
        
        session.DisplayingCorrectAnswer = false;
        session.FinishedOn = DateTime.UtcNow;
        session.Timer = null;
        session.RequiresSave = true;
        session.CurrentQuestion = null;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.DisplayingCorrectAnswer,
            state.Timer,
            state.IsFinished,
            state.CurrentQuestion
        });
        
        return Unit.Value;
    }
}