using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class DisplaySponsoredQuestionCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender) : ICommandHandler<DisplaySponsoredQuestionCommand>
{
    public async ValueTask<Unit> Handle(DisplaySponsoredQuestionCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return Unit.Value;
        
        var extraTime = session.CurrentQuestion?.QuestionParts.Select(x => x.Length ?? 0).Sum() ?? 0;

        session.DisplayingSponsoredMessage = false;
        session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion + extraTime);
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.DisplayingSponsoredMessage,
            state.Timer
        });
        
        return Unit.Value;
    }
}