using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public class PresentingRoundState : CommonSessionState
{
    public PresentingRoundState()
    {
    }
    
    public PresentingRoundState(Session session)
    {
        session.GameState.CurrentRound++;
        if (session.GameState.CurrentRound > session.Package.Rounds.Count) return;
        
        var packageRound = session.Package.Rounds[session.GameState.CurrentRound - 1];
        session.GameState.Round = new SessionRound
        {
            Name = packageRound.Name,
            Themes = packageRound.Themes.Select(x => new SessionTheme
            {
                Name = x.Name,
                Questions = x.Questions.Select(y => new SessionGridQuestion
                {
                    Price = y.DisplayPrice
                }).ToList()
            }).ToList()
        };
        session.GameState.Timer = SessionTimer.Create(8);
        session.GameState.PlayAreaState = SessionPlayAreaState.PresentingRound;
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        if (session.GameState.NextActionExecutedBy == Guid.Empty)
        {
            session.GameState.NextActionExecutedBy = session.GameState.Showman.Id;
            session.GameState.CurrentActionParticipants.Clear();
            session.GameState.CurrentActionParticipants.Add(new SessionActionParticipant { Id = session.GameState.Showman.Id });
            session.GameState.Timer = SessionTimer.Create(session.Rules.TimeToGiveSecretQuestionAway);
            session.GameState.PlayAreaState = SessionPlayAreaState.SelectingQuestion;
            session.State = new SelectingPlayerState();
            session.AddEvent(new SelectingPlayer());
        }
        else
        {
            session.State = new SelectingQuestionState(session);
            session.AddEvent(new SelectingQuestion());
        }
    }
}