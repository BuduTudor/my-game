using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class StartCollectingFinaleAnswersCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender) : ICommandHandler<StartCollectingFinaleAnswersCommand>
{
    public async ValueTask<Unit> Handle(StartCollectingFinaleAnswersCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session?.CurrentQuestion == null) return Unit.Value;
        
        var players = session.Players.Where(x => x is { CurrentScore: > 0, IsDisconnected: false, FinalRoundBet: null }).ToList();
        foreach (var player in players)
        {
            player.FinalRoundBet = player.CurrentScore;
        }
        
        session.BettingOnFinalRound = false;
        session.AnsweringFinalRound = true;
        session.UserRemovingTheme = null;
        var extraTime = session.CurrentQuestion.QuestionParts.Select(x => x.Length ?? 0).Sum();
        session.Timer = new GameSessionTimer(session.Rules.TimeToThinkOnFinalQuestion + extraTime);
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.AnsweringFinalRound,
            state.UserRemovingTheme,
            state.Timer,
            state.BettingOnFinalRound
        });
        
        return Unit.Value;
    }
}