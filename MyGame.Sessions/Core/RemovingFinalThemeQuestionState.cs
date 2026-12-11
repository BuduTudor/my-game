using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

[SessionState("session:state:removing-final-theme-question:v1")]
public class RemovingFinalThemeQuestionState : CommonSessionState
{
    public override void HandleTick(Session session)
    {
    }
}