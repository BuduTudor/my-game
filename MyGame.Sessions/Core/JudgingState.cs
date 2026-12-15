using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:judging:v1")]
public class JudgingState : CommonSessionState
{
    public JudgingState()
    {
        
    }

    public JudgingState(Session session)
    {
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingPlayerAnswer;
        session.GameState.Action = new SessionAction
        {
            Actor = session.GameState.Showman.Id,
            Kind = SessionActionKind.Decide,
            Target = GetNextDecisionPlayer(session)?.Id
        };
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
        session.AddEvent(new JudgingAnswers());
    }
    
    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        if (session.GameState.Action.Target == null)
        {
            session.State = new DisplayingQuestionAnswerState(session);
            return;
        }
        
        Decide(session, session.GameState.Action.Target.Value, false);
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not SubmitAnswerCorrectnessCommand answerCorrectnessCommand) return;

        if (session.GameState.Showman.Id != userContext.Id) return;
        
        var player = session.GameState.Players.FirstOrDefault(x => x.Id == session.GameState.Action.Target);
        if (player == null) return;
        
        Decide(session, player.Id, answerCorrectnessCommand.IsCorrect);
    }
    
    private static SessionPlayer? GetNextDecisionPlayer(Session session)
    {
        return session.GameState.Players.FirstOrDefault(x => x is { IsDisconnected: false, AnswerCorrect: null });
    }

    private static void Decide(Session session, Guid playerId, bool correct)
    {
        var player = session.GameState.Players.FirstOrDefault(x => x.Id == playerId);
        if (player == null) return;

        var price = player.BetAmount ?? Math.Abs(player.Score);
        player.AnswerCorrect = correct;
        player.Score += correct ? price : -price;
        var nextPlayer = GetNextDecisionPlayer(session);
        if (nextPlayer == null)
        {
            session.State = new DisplayingQuestionAnswerState(session);
        }
        else
        {
            session.GameState.Action.Target = nextPlayer.Id;
            session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
        }
        
        session.AddEvent(new QuestionAnswered
        {
            QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty,
            PlayerId = player.Id,
            Correct = correct,
            Change = correct ? price : -price
        });
    }
}