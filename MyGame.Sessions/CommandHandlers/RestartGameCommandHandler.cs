using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class RestartGameCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<RestartGameCommand>
{
    public async ValueTask<Unit> Handle(RestartGameCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null ||
            session.Showman.Id != userContext.Id) return Unit.Value;
        
        session.IsStarted = false;
        session.PausedAt = null;
        session.FinishedOn = null;
        session.UserSelectingPlayer = null;
        session.UserSelectingQuestion = null;
        session.PresentingRound = false;
        session.CurrentQuestion = null;
        session.Timer = null;
        session.PreviousTimer = null;
        session.UserAnsweringQuestion = null;
        session.ShowmanDeciding = false;
        session.UserMakingABet = null;
        session.CurrentRound = 1;
        session.DisplayingCorrectAnswer = false;
        session.AnsweringFinalRound = false;
        session.UserRemovingTheme = null;
        session.UserAwaitingFinaleDecision = null;
        session.BettingOnFinalRound = false;
        session.DisplayingSponsoredMessage = false;
        session.Rounds.ForEach(x =>
        {
            x.Themes.ForEach(y =>
            {
                y.IsRemoved = false;
                y.Questions.ForEach(z =>
                {
                    z.IsComplete = false;
                });
            });
        });
        session.Players.ForEach(x =>
        {
            x.CurrentScore = 0;
            x.IsReady = false;
            x.IsFullSend = false;
            x.MustFullSend = false;
            x.BetPrice = null;
            x.BetHidden = false;
            x.PassOnBet = false;
            x.FinalRoundBet = null;
            x.FinalRoundAnswer = null;
            x.DecisionTakenInFinale = false;
        });
        session.RequiresSave = true;

        await gameStateSender.SendGameStateAsync(session.Id);
        
        return Unit.Value;
    }
}