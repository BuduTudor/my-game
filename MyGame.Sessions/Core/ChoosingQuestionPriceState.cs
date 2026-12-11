using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

[SessionState("session:state:choosing-question-price:v1")]
public class ChoosingQuestionPriceState : CommonSessionState
{
    public override void HandleTick(Session session)
    {
    }
}