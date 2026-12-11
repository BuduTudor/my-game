namespace MyGame.Sessions.Core;

[SessionState("session:state:answering-question:v1")]
public class AnsweringQuestionState : CommonSessionState
{
    public override void HandleTick(Session session)
    {
    }
}