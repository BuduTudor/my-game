using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Extensions;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SelectNextRoundCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<SelectNextRoundCommand>
{
    public async ValueTask<Unit> Handle(SelectNextRoundCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null || session.Showman.Id != userContext.Id) return Unit.Value;
        
        var currentRound = session.Rounds[session.CurrentRound - 1];
        if (currentRound.IsFinal) return Unit.Value;

        session.Players.ForEach(x =>
        {
            x.BetPrice = null;
            x.IsFullSend = false;
            x.MustFullSend = false;
            x.MustMakeABet = false;
            x.PassOnBet = false;
        });

        session.CurrentQuestion = null;
        session.UserAnsweringQuestion = null;
        session.UserMakingABet = null;
        session.UserSelectingPlayer = null;
        session.DisplayingCorrectAnswer = false;
        session.UserSelectingQuestion = null;

        session.PreviousTimer = null;
        session.Timer = new GameSessionTimer(8);
        session.PresentingRound = true;
        session.CurrentRound = session.CurrentRound + 1;

        var round = session.Rounds[session.CurrentRound - 1];
        var availableThemes = round.Themes.Where(x => !x.IsRemoved).ToList();
        switch (round.IsFinal)
        {
            case true when availableThemes.Count > 1:
            {
                if (session.Players.All(x => x.CurrentScore <= 0))
                {
                    foreach (var player in session.Players)
                    {
                        player.CurrentScore = 1;
                    }
                }
                var players = session.Players.Where(x => x is { CurrentScore: > 0, IsDisconnected: false }).OrderBy(x => x.CurrentScore).ToList();
                if (players.Count != 0)
                {
                    session.UserRemovingTheme = players[0].Id;
                    session.Timer = new GameSessionTimer(3);
                }
                else
                {
                    session.FinishedOn = DateTime.UtcNow;
                }

                break;
            }
            case true when availableThemes.Count == 1:
                session.UserRemovingTheme = null;
                session.CurrentQuestion = availableThemes[0].Questions[0].ToCurrentQuestion(availableThemes[0], userContext.Id);
                session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
                session.BettingOnFinalRound = true;
                break;
            default:
            {
                var players = session.Players.Where(x => !x.IsDisconnected).ToList();
                if (players.Count != 0)
                {
                    var minScore = players.Min(x => x.CurrentScore);
                    var eligiblePlayers = players.Where(x => x.CurrentScore == minScore).ToList();
                    session.UserSelectingQuestion = eligiblePlayers[0].Id;
                    session.LastQuestionSelectedBy = eligiblePlayers[0].Id;
                }

                break;
            }
        }

        session.RequiresSave = true;

        await gameStateSender.SendGameStateAsync(session.Id);
        
        return Unit.Value;
    }
}