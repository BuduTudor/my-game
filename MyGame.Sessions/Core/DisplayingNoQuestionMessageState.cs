using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-no-question-message:v1")]
public class DisplayingNoQuestionMessageState : CommonSessionState
{
    public override void HandleTick(Session session)
    {
    }
}