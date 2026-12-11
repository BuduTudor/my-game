using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-secret-question-message:v1")]
public class DisplayingSecretQuestionMessageState : CommonSessionState
{
    public override void HandleTick(Session session)
    {
    }
}