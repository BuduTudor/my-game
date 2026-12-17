using System.Security.Cryptography;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:removing-final-theme-question:v1")]
public class RemovingFinalThemeQuestionState : CommonSessionState
{
    public RemovingFinalThemeQuestionState()
    {
    }

    public RemovingFinalThemeQuestionState(Session session)
    {
        var state = session.GameState;
        session.RemainingQuestions.Clear();
        state.AnsweredQuestions.Clear();
        state.PlayAreaState = SessionPlayAreaState.RemovingFinalThemes;
        SessionPlayer? firstPlayer = null;
        foreach (var player in state.Players.Where(x => !x.IsDisconnected))
        {
            if (firstPlayer == null || player.Score < firstPlayer.Score)
            {
                firstPlayer = player;
            }
        }
        state.Action = new SessionAction
        {
            Actor = firstPlayer?.Id ?? state.Showman.Id,
            Kind = SessionActionKind.ChooseOption
        };
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToSelectFinalTheme));
        session.AddEvent(new RemovingFinalTheme());
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not RemoveFinaleThemeCommand removeFinaleThemeCommand) return;
        
        if (session.GameState.Action.Actor != userContext.Id) return;

        RemoveTheme(session, removeFinaleThemeCommand.ThemeId);
    }

    public override void HandleTick(Session session)
    {
        var state = session.GameState;
        if (!state.Timer.IsExpired()) return;
        
        var themes = session.Package.Rounds.Last().Themes.Select(x => x.Id).Except(state.AnsweredQuestions).ToArray();
        if (themes.Length == 1)
        {
            TransitionToNextState(session);
            return;
        }

        if (state.PreviousTimer == null)
        {
            var index = RandomNumberGenerator.GetInt32(0, themes.Length);
            var themeId = themes[index];
            RemoveTheme(session, themeId);
        }
        else
        {
            state.PreviousTimer = null;
            state.CurrentQuestion = null;
            var availablePlayers = state.Players.Where(x => !x.IsDisconnected).ToArray();
            var currentPlayer = availablePlayers.FirstOrDefault(x => x.Id == state.Action.Actor);
        
            var index = currentPlayer != null
                ? availablePlayers.IndexOf(currentPlayer)
                : availablePlayers.Length > 0 ? 0 : -1;
        
            var playerId = index == -1 ? state.Showman.Id : availablePlayers[(index + 1) % availablePlayers.Length].Id;
            state.Action.Actor = playerId;
            state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToSelectFinalTheme));
            session.AddEvent(new RemovingFinalTheme());
        }
    }

    private static void RemoveTheme(Session session, Guid themeId)
    {
        session.GameState.AnsweredQuestions.Add(themeId);
        session.GameState.CurrentQuestion = themeId;
        session.GameState.PreviousTimer = session.GameState.Timer;
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(2));
        session.AddEvent(new FinaleThemeRemoved { ThemeId = themeId });
    }

    private static void TransitionToNextState(Session session)
    {
        var theme = session.Package.Rounds.Last().Themes.First(x => !session.GameState.AnsweredQuestions.Contains(x.Id));
        session.GameState.CurrentQuestion = theme.Questions.First().Id;
        session.GameState.QuestionPrice = 1;
        session.State = new BettingForAllState(session);
        session.AddEvent(new BettingStarted());
    }
}