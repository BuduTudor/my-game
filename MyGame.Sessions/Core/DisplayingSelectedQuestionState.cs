using System.Security.Cryptography;
using MyGame.Packages.Contracts.Models;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-selected-question:v1")]
public class DisplayingSelectedQuestionState : CommonSessionState
{
    private static readonly TimeSpan IntentDebounceDelay = TimeSpan.FromMilliseconds(250);

    private SessionTimer? _remainingTimerToSendIntent;

    public DisplayingSelectedQuestionState()
    {
    }
    
    public DisplayingSelectedQuestionState(Session session, bool actorAlreadySelected = false)
    {
        var state = session.GameState;
        foreach (var player in state.Players)
        {
            player.ClearQuestionStatus();
        }
        state.PlayAreaState = SessionPlayAreaState.DisplayingSelectedQuestion;
        if (!actorAlreadySelected)
        {
            state.Action = new SessionAction { Kind = SessionActionKind.WaitIntent, Target = state.Action.Target };
        }
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion + session.GetSelectedQuestion()?.GetQuestionDuration() ?? 0));
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        switch (command)
        {
            case SendIntentionToAnswerCommand:
                HandleIntention(session, userContext.Id);
                break;

            case SubmitAnswerCorrectnessCommand correctness:
                HandleAnswerCorrectness(session, correctness.IsCorrect, userContext);
                break;

            case SkipCurrentQuestionCommand:
                HandleSkip(session, userContext);
                break;
        }
    }

    public override void HandleTick(Session session)
    {
        var state = session.GameState;

        if (state.Timer.IsExpired())
        {
            if (state.CurrentQuestion is { } questionId)
                session.AddEvent(new QuestionAnswered { QuestionId = questionId, Correct = false });
            EndQuestion(session);
            return;
        }

        if (state.Action is { Kind: SessionActionKind.WaitIntent, LastIntentAt: { } lastIntentAt } &&
            DateTimeOffset.UtcNow - lastIntentAt >= IntentDebounceDelay)
        {
            var candidates = state.Players.Where(x => x is { HasIntention: true, Tried: false }).ToList();
            if (candidates.Count == 0) return;

            var picked = candidates[RandomNumberGenerator.GetInt32(0, candidates.Count)];
            state.Action.Kind = SessionActionKind.Answer;
            state.Action.Actor = picked.Id;
            foreach (var player in state.Players)
            {
                player.HasIntention = false;
            }

            state.Timer.Pause();
            _remainingTimerToSendIntent = state.Timer;
            state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
            session.AddEvent(new PlayerAnswering
            {
                PlayerId = picked.Id,
                QuestionId = state.CurrentQuestion ?? Guid.Empty
            });
        }
    }

    private static void HandleIntention(Session session, Guid playerId)
    {
        if (session.GameState.Action.Kind != SessionActionKind.WaitIntent ||
            session.GameState.RunningState != SessionRunningState.Running) return;

        var player = session.GameState.Players.FirstOrDefault(x => x.Id == playerId);
        if (player == null || player.Tried) return;

        if (!player.HasIntention)
        {
            player.HasIntention = true;
            session.AddEvent(new PlayerWantsToAnswerQuestion
            {
                PlayerId = player.Id,
                QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty
            });
        }

        session.GameState.Action.LastIntentAt = DateTimeOffset.UtcNow;
    }

    private void HandleAnswerCorrectness(Session session, bool isCorrect, IUserContext userContext)
    {
        if (!IsShowman(session, userContext) ||
            session.GameState.RunningState != SessionRunningState.Running) return;

        if (session.GameState.Action is not { Kind: SessionActionKind.Answer, Actor: { } actorId }) return;

        var answeringPlayer = session.GameState.Players.FirstOrDefault(x => x.Id == actorId);
        if (answeringPlayer == null) return;

        answeringPlayer.Tried = true;
        answeringPlayer.HasIntention = false;

        if (!session.Questions.TryGetValue(session.GameState.CurrentQuestion ?? Guid.Empty, out var question)) return;

        var price = question.PriceNumberSet?.Minimum ?? question.DisplayPrice;
        if (session.GameState.Action.Actor != null)
        {
            if (answeringPlayer is { BetAmount: not null })
            {
                price = answeringPlayer.BetAmount.Value;
            }
        }

        if (isCorrect)
        {
            answeringPlayer.Score += price;
            EndQuestion(session, answeringPlayer.Id, question);
            session.AddEvent(new QuestionAnswered
            {
                QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty,
                PlayerId = answeringPlayer.Id,
                Correct = true,
                Change = price
            });
        }
        else
        {
            answeringPlayer.Score -= price;
            if (question.QuestionType == QuestionType.WithSecret ||
                question.QuestionType == QuestionType.WithSecretAndCostAnnouncedBeforeGiving ||
                question.QuestionType == QuestionType.WithSecretWithoutQuestion ||
                question.QuestionType == QuestionType.WithStake ||
                !session.GameState.Players.Any(x => x is { IsDisconnected: false, Tried: false } && x.Id != answeringPlayer.Id))
            {
                EndQuestion(session, question: question);
            }
            else
            {
                session.GameState.Action.Actor = null;
                session.GameState.Action.Kind = SessionActionKind.WaitIntent;
                session.GameState.Action.LastIntentAt = null;
                session.GameState.Timer = _remainingTimerToSendIntent ?? session.GameState.Timer;
            }
            
            session.AddEvent(new QuestionAnswered
            {
                QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty,
                PlayerId = answeringPlayer.Id,
                Correct = false,
                Change = -price
            });
        }
    }

    private static void HandleSkip(Session session, IUserContext userContext)
    {
        if (!IsShowman(session, userContext) ||
            session.GameState.RunningState != SessionRunningState.Running) return;

        EndQuestion(session);
        
        if (session.GameState.CurrentQuestion is { } questionId)
            session.AddEvent(new QuestionSkipped { QuestionId = questionId });
    }

    private static void EndQuestion(Session session, Guid? answeredBy = null, PackageQuestion? question = null)
    {
        var state = session.GameState;

        if (state.CurrentQuestion is { } questionId)
        {
            state.AnsweredQuestions.Add(questionId);
            session.RemainingQuestions.Remove(questionId);
            MarkThemeCompletion(session);
        }

        foreach (var player in state.Players)
        {
            player.ClearQuestionStatus();
        }

        state.Action.Actor = null;
        state.Action.Target = answeredBy ?? state.Action.Target;
        session.State = new DisplayingQuestionAnswerState(session);
    }

    private static void MarkThemeCompletion(Session session)
    {
        if (session.GameState.CurrentRound < 1 || session.GameState.CurrentRound > session.Package.Rounds.Count) return;

        foreach (var theme in session.Package.Rounds[session.GameState.CurrentRound - 1].Themes)
        {
            if (theme.Questions.All(x => session.GameState.AnsweredQuestions.Contains(x.Id)))
                session.GameState.FinishedThemes.Add(theme.Id);
        }
    }
}
