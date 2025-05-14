using Mediator;
using MyGame.Security.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class TransitionToNextQuestionCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IMediator mediator) : ICommandHandler<TransitionToNextQuestionCommand>
{
    public async ValueTask<Unit> Handle(TransitionToNextQuestionCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return Unit.Value;
        
        var questions = session.Rounds[session.CurrentRound - 1].Themes.SelectMany(x => x.Questions).Where(x => !x.IsComplete).ToList();
        if (questions.Count == 0)
        {
            using (new UserImpersonator(session.GetImpersonatedUser(session.Showman.Id)))
            {
                await mediator.Send(new SelectNextRoundCommand(session.Id), cancellationToken);
            }
            return Unit.Value;
        }

        session.CurrentQuestion = null;
        session.DisplayingCorrectAnswer = false;
        session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.CurrentQuestion,
            state.DisplayingCorrectAnswer,
            state.Timer
        });
        
        return Unit.Value;
    }
}