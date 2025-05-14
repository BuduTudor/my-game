using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Extensions;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class RemoveFinaleThemeCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<RemoveFinaleThemeCommand>
{
    public async ValueTask<Unit> Handle(RemoveFinaleThemeCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session is not { PausedAt: null } ||
            session.UserRemovingTheme != userContext.Id) return Unit.Value;
        
        var player = session.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player is not { CurrentScore: > 0 }) return Unit.Value;
        
        var round = session.Rounds[session.CurrentRound - 1];
        var theme = round.Themes.FirstOrDefault(x => x.Id == command.ThemeId);
        if (!round.IsFinal || theme == null) return Unit.Value;
        
        theme.IsRemoved = true;
        var availableThemes = round.Themes.Where(x => !x.IsRemoved).ToList();

        if (availableThemes.Count == 1)
        {
            session.UserRemovingTheme = null;
            session.CurrentQuestion = availableThemes[0].Questions[0].ToCurrentQuestion(availableThemes[0], userContext.Id);
            session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
            session.BettingOnFinalRound = true;
        }
        else
        {
            var players = session.Players.Where(x => x is { CurrentScore: > 0, IsDisconnected: false }).ToList();
            var playerIndex = players.IndexOf(player);
            var nextIndex = (playerIndex + 1) % players.Count;
            session.UserRemovingTheme = players[nextIndex].Id;
            session.Timer = new GameSessionTimer(session.Rules.TimeToSelectFinalTheme);
        }

        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.UserRemovingTheme,
            state.CurrentQuestion,
            state.Timer,
            state.BettingOnFinalRound,
            state.Round
        });
        
        return Unit.Value;
    }
}