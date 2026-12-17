using MyGame.Packages.Contracts.Models;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Extensions;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:highlighting-selected-question:v1")]
public class HighlightingSelectedQuestionState : CommonSessionState
{
    public HighlightingSelectedQuestionState()
    {
    }
    
    public HighlightingSelectedQuestionState(Session session)
    {
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(2));
    }

    public override void HandleTick(Session session)
    {
        var state = session.GameState;
        if (!state.Timer.IsExpired()) return;

        var question = session.GetSelectedQuestion();
        if (question == null)
        {
            session.State = new SelectingQuestionState(session);
            session.AddEvent(new SelectingQuestion());
            return;
        }
        
        var picker = state.Action.Actor;
        switch (question.QuestionType)
        {
            case QuestionType.WithSecret or QuestionType.WithSecretAndCostAnnouncedBeforeGiving
                or QuestionType.WithSecretWithoutQuestion:
                session.State = new DisplayingSecretQuestionMessageState(session);
                session.AddEvent(new SecretQuestionSelected { QuestionId = question.Id });
                break;
            case QuestionType.NoRisk:
                session.State = new DisplayingNoRiskMessageState(session);
                session.AddEvent(new NoRiskQuestionSelected { QuestionId = question.Id });
                break;
            case QuestionType.WithStake:
                state.Action = new SessionAction
                {
                    Actor = picker,
                    Kind = SessionActionKind.Bet,
                    Target = picker
                };
                session.State = new BettingQuestionState(session);
                session.AddEvent(new BettingStarted { QuestionId = question.Id });
                break;
            case QuestionType.WithStakeForAll:
                state.Action = new SessionAction
                {
                    Actor = null,
                    Kind = SessionActionKind.Bet,
                    Target = picker
                };
                session.State = new BettingForAllState(session);
                session.AddEvent(new BettingStarted { QuestionId = question.Id });
                break;
            case QuestionType.ForAll:
                state.Action = new SessionAction
                {
                    Actor = null,
                    Kind = question.GetActionKind(),
                    Target = picker
                };
                session.State = new DisplayingSelectedQuestionState(session);
                session.AddEvent(new DisplayingSelectedQuestion { QuestionId = question.Id });
                break;
            default:
                state.Action = new SessionAction
                {
                    Target = picker,
                    Kind = SessionActionKind.WaitIntent
                };
                session.State = new DisplayingSelectedQuestionState(session);
                session.AddEvent(new DisplayingSelectedQuestion { QuestionId = question.Id });
                break;
        }
    }
}
