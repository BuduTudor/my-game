using MyGame.Packages.Contracts.Models;
using MyGame.Sessions.Contracts.Events;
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
        if (!session.GameState.Timer.IsExpired()) return;

        var question = session.GetSelectedQuestion();
        if (question == null)
        {
            session.State = new SelectingQuestionState(session);
            session.AddEvent(new SelectingQuestion());
            return;
        }

        var picker = session.GameState.Action.Actor;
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
                // TODO: Implement bet
                break;
            case QuestionType.WithStakeForAll:
                // TODO: Implement bet for all
                break;
            case QuestionType.ForAll:
                session.GameState.Action = new SessionAction
                {
                    Actor = null,
                    Kind = SessionActionKind.Answer,
                    Target = picker
                };
                session.State = new DisplayingSelectedQuestionState(session);
                session.AddEvent(new DisplayingSelectedQuestion { QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty });
                break;
            default:
                session.GameState.Action = new SessionAction
                {
                    Target = picker,
                    Kind = SessionActionKind.WaitIntent
                };
                session.State = new DisplayingSelectedQuestionState(session);
                session.AddEvent(new DisplayingSelectedQuestion { QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty });
                break;
        }
    }
}
