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
        var state = session.GameState;
        state.PlayAreaState = SessionPlayAreaState.DisplayingPlayerAnswer;
        state.Action = new SessionAction
        {
            Actor = state.Showman.Id,
            Kind = SessionActionKind.Decide,
            Target = GetNextDecisionPlayer(session)?.Id
        };
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
        session.AddEvent(new JudgingAnswers());
    }
    
    public override void HandleTick(Session session)
    {
        var state = session.GameState;
        if (!state.Timer.IsExpired()) return;

        if (state.Action.Target == null)
        {
            session.State = new DisplayingQuestionAnswerState(session);
            return;
        }
        
        Decide(session, state.Action.Target.Value, false);
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not SubmitAnswerCorrectnessCommand answerCorrectnessCommand) return;

        var state = session.GameState;
        if (state.Showman.Id != userContext.Id) return;
        
        var player = state.Players.FirstOrDefault(x => x.Id == state.Action.Target);
        if (player == null) return;
        
        Decide(session, player.Id, answerCorrectnessCommand.IsCorrect, answerCorrectnessCommand.Multiplier);
    }
    
    private static SessionPlayer? GetNextDecisionPlayer(Session session)
    {
        return session.GameState.Players.FirstOrDefault(x => x is { IsDisconnected: false, AnswerCorrect: null });
    }

    private static void Decide(Session session, Guid playerId, bool correct, double multiplier = 1)
    {
        var state = session.GameState;
        var player = state.Players.FirstOrDefault(x => x.Id == playerId);
        if (player == null) return;
        
        var price = player.BetAmount ?? state.QuestionPrice ?? (state.CurrentRound == session.Package.Rounds.Count ? 1 : session.GetSelectedQuestion()?.DisplayPrice ?? 1);
        var change = correct ? (int)Math.Round(price * multiplier) : -price;
        player.AnswerCorrect = correct;
        player.Score += change;
        var nextPlayer = GetNextDecisionPlayer(session);
        if (nextPlayer == null)
        {
            if (state.CurrentQuestion is { } questionId)
            {
                state.AnsweredQuestions.Add(questionId);
                session.RemainingQuestions.Remove(questionId);
                session.MarkThemeCompletion();
            }

            state.Action.Kind = SessionActionKind.None;
            session.State = new DisplayingQuestionAnswerState(session);
        }
        else
        {
            state.Action.Target = nextPlayer.Id;
            state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
        }
        
        session.AddEvent(new QuestionAnswered
        {
            QuestionId = state.CurrentQuestion ?? Guid.Empty,
            PlayerId = player.Id,
            Correct = correct,
            Change = change
        });
    }
}