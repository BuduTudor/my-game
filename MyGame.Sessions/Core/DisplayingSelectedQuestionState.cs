using System.Globalization;
using System.Security.Cryptography;
using MyGame.Packages.Contracts.Models;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Extensions;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-selected-question:v1")]
public class DisplayingSelectedQuestionState : CommonSessionState
{
    private static readonly TimeSpan IntentDebounceDelay = TimeSpan.FromMilliseconds(250);

    public DisplayingSelectedQuestionState()
    {
    }

    public DisplayingSelectedQuestionState(Session session, bool keepBets = false)
    {
        var state = session.GameState;
        if (!keepBets)
        {
            foreach (var player in state.Players)
            {
                player.ClearQuestionStatus();
            }
        }
        state.PlayAreaState = SessionPlayAreaState.DisplayingSelectedQuestion;
        var time = state.CurrentRound == session.Package.Rounds.Count 
            ? session.Rules.TimeToThinkOnFinalQuestion
            : session.Rules.TimeToAnswerQuestion;
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(time + session.GetSelectedQuestion()?.GetQuestionDuration() ?? 0));
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        switch (command)
        {
            case SendIntentionToAnswerCommand:
                HandleIntention(session, userContext.Id);
                break;

            case SubmitAnswerCorrectnessCommand correctness:
                HandleAnswerCorrectness(session, correctness.IsCorrect, correctness.Multiplier, userContext);
                break;

            case PassQuestionCommand:
                HandlePass(session, userContext);
                break;

            case SkipCurrentQuestionCommand:
                HandleSkip(session, userContext);
                break;
            
            case SubmitAnswerCommand answerCommand:
                HandleAnswer(session, answerCommand, userContext);
                break;
        }
    }

    public override void HandleTick(Session session)
    {
        var state = session.GameState;

        if (state.Timer.IsExpired())
        {
            HandleTimerExpired(session);
            return;
        }

        if (state.Action is { Kind: SessionActionKind.WaitIntent, LastIntentAt: { } lastIntentAt } &&
            DateTimeOffset.UtcNow - lastIntentAt >= IntentDebounceDelay)
        {
            var candidates = state.Players.Where(x => x is { HasIntention: true, Tried: false }).ToList();
            if (candidates.Count == 0) return;

            var question = session.GetSelectedQuestion()!;
            var picked = candidates[RandomNumberGenerator.GetInt32(0, candidates.Count)];
            state.Action.Kind = question.GetActionKind();
            
            state.Action.Actor = picked.Id;
            foreach (var player in state.Players)
            {
                player.HasIntention = false;
            }

            state.Timer.Pause();
            state.PreviousTimer = state.Timer;
            state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
            session.AddEvent(new PlayerAnswering
            {
                PlayerId = picked.Id,
                QuestionId = question.Id
            });
        }
    }

    private static void HandleIntention(Session session, Guid playerId)
    {
        var state = session.GameState;
        if (session.GameState.Action.Kind != SessionActionKind.WaitIntent ||
            session.GameState.RunningState != SessionRunningState.Running) return;

        var player = session.GameState.Players.FirstOrDefault(x => x.Id == playerId);
        if (player == null || player.Tried || player.Passed) return;

        if (!player.HasIntention)
        {
            player.HasIntention = true;
            session.AddEvent(new PlayerWantsToAnswerQuestion
            {
                PlayerId = player.Id,
                QuestionId = state.CurrentQuestion ?? Guid.Empty
            });
        }

        state.Action.LastIntentAt = DateTimeOffset.UtcNow;
    }

    private static void HandleAnswerCorrectness(Session session, bool isCorrect, double multiplier, IUserContext userContext)
    {
        var state = session.GameState;
        
        if (!IsShowman(session, userContext) ||
            state.RunningState != SessionRunningState.Running) return;

        if (state.Action is not { Kind: SessionActionKind.Answer, Actor: { } actorId }) return;

        var answeringPlayer = state.Players.FirstOrDefault(x => x.Id == actorId);
        if (answeringPlayer == null) return;

        answeringPlayer.Tried = true;
        answeringPlayer.HasIntention = false;

        if (!session.Questions.TryGetValue(state.CurrentQuestion ?? Guid.Empty, out var question)) return;

        var price = GetQuestionPrice(answeringPlayer, session);

        if (isCorrect)
        {
            var change = (int)Math.Round(price * multiplier);
            answeringPlayer.AnswerCorrect = true;
            answeringPlayer.Score += change;
            EndQuestion(session, answeringPlayer.Id);
            session.AddEvent(new QuestionAnswered
            {
                QuestionId = state.CurrentQuestion ?? Guid.Empty,
                PlayerId = answeringPlayer.Id,
                Correct = true,
                Change = change
            });
        }
        else
        {
            answeringPlayer.AnswerCorrect = false;
            if (question.QuestionType == QuestionType.NoRisk)
            {
                price = 0;
            }
            
            answeringPlayer.Score -= price;
            if (question.QuestionType == QuestionType.WithSecret ||
                question.QuestionType == QuestionType.WithSecretAndCostAnnouncedBeforeGiving ||
                question.QuestionType == QuestionType.WithSecretWithoutQuestion ||
                question.QuestionType == QuestionType.WithStake ||
                question.QuestionType == QuestionType.NoRisk ||
                !state.Players.Any(x => x is { IsDisconnected: false, Tried: false } && x.Id != answeringPlayer.Id))
            {
                EndQuestion(session);
            }
            else
            {
                state.Action.Actor = null;
                state.Action.Kind = SessionActionKind.WaitIntent;
                state.Action.LastIntentAt = null;
                state.Timer = state.PreviousTimer ?? SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
                state.Timer.Unpause();
                state.PreviousTimer = null;
            }
            
            session.AddEvent(new QuestionAnswered
            {
                QuestionId = state.CurrentQuestion ?? Guid.Empty,
                PlayerId = answeringPlayer.Id,
                Correct = false,
                Change = -price
            });
        }
    }

    private static void HandleSkip(Session session, IUserContext userContext)
    {
        var state = session.GameState;
        if (!IsShowman(session, userContext) ||
            state.RunningState != SessionRunningState.Running) return;

        EndQuestion(session);
        
        if (state.CurrentQuestion is { } questionId)
            session.AddEvent(new QuestionSkipped { QuestionId = questionId });
    }

    private static void HandlePass(Session session, IUserContext userContext)
    {
        var state = session.GameState;
        if (state.RunningState != SessionRunningState.Running ||
            state.Action.Kind != SessionActionKind.WaitIntent) return;

        var player = state.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player is not { IsDisconnected: false, Tried: false, Passed: false }) return;

        player.Passed = true;
        player.HasIntention = false;

        session.AddEvent(new PlayerPassedQuestion
        {
            PlayerId = player.Id,
            QuestionId = state.CurrentQuestion ?? Guid.Empty
        });

        if (!state.Players.Any(x => x is { IsDisconnected: false, Tried: false, Passed: false }))
        {
            EndQuestion(session);
        }
    }

    private static void HandleAnswer(Session session, SubmitAnswerCommand command, IUserContext userContext)
    {
        var state = session.GameState;
        if (state.RunningState != SessionRunningState.Running) return;
        
        var player = state.Players.FirstOrDefault(x => x.Id == userContext.Id);
        var question = session.GetSelectedQuestion();
        
        var connectedPlayers = state.Players
            .Where(x => !x.IsDisconnected)
            .ToArray();
        if (player is not { Tried: false } ||
            question == null ||
            (state.Action.Actor != null && state.Action.Actor != player.Id)) return;

        if (question.AnswerType == AnswerType.Text)
        {
            if (state.Action.Kind != SessionActionKind.WriteAnswer) return;
            
            player.Tried = true;
            player.WrittenAnswer = command.Text;
            session.AddEvent(new PlayerHasSentWrittenAnswer
                { QuestionId = question.Id, PlayerId = player.Id, Answer = command.Text });
            if (connectedPlayers.All(x => x.Tried))
            {
                session.State = new JudgingState(session);
            }
            return;
        }

        var price = GetQuestionPrice(player, session);
        var correct = false;
        player.ChosenOption = command.Option;
        if (question.AnswerType == AnswerType.Number)
        {
            if (command.Option == null || state.Action.Kind != SessionActionKind.WriteAnswer) return;
            
            if (int.TryParse(question.RightAnswer, out var answer))
            {
                var deviation = question.AnswerDeviation ?? 0;
                correct = Math.Abs(answer - command.Option.Value) <= deviation;
            }
            else
            {
                price = 0;
            }
        }
        else if (question.AnswerType == AnswerType.Selection)
        {
            if (command.Option == null || state.Action.Kind != SessionActionKind.ChooseOption) return;
            
            var correctOptionIndex = -1;
            for (var i = 0; i < question.AnswerOptions.Count; ++i)
            {
                if (question.RightAnswer == question.AnswerOptions[i].Name)
                {
                    correctOptionIndex = i;
                    break;
                }
            }

            if (correctOptionIndex != -1)
            {
                var userOptionIndex = command.Option.Value;
                correct = userOptionIndex == correctOptionIndex;
            }
            else
            {
                price = 0;
            }
        }
        else if (question.AnswerType == AnswerType.Point)
        {
            if (command.Text == null || state.Action.Kind != SessionActionKind.WriteAnswer) return;

            player.PointAnswer = command.Text;
            if (!TryParseRightPoint(question.RightAnswer, out var rightX, out var rightY, out var aspectRatio))
            {
                price = 0;
            }
            else if (TryParsePlayerPoint(command.Text, out var playerX, out var playerY))
            {
                correct = IsPointAnswerRight(rightX, rightY, aspectRatio, playerX, playerY, question.AnswerDeviation ?? 0);
            }
        }

        if (question.QuestionType == QuestionType.NoRisk && !correct)
        {
            price = 0;
        }

        player.Score = correct ? player.Score + price : player.Score - price;
        player.AnswerCorrect = correct;
        player.Tried = true;

        if (state.PreviousTimer != null)
        {
            state.Timer = state.PreviousTimer;
            state.Timer.Unpause();
            state.PreviousTimer = null;
        }

        if (question.IsForAll())
        {
            if (connectedPlayers.All(x => x.Tried))
            {
                EndQuestion(session);
            }
        }
        else if (question.QuestionType is QuestionType.Standard)
        {
            if (correct)
            {
                EndQuestion(session, player.Id);
            }
            else if (!connectedPlayers.All(x => x.Tried))
            {
                state.Action.Kind = SessionActionKind.WaitIntent;
                state.Action.Actor = null;
            }
            else
            {
                EndQuestion(session);
            }
        }
        else
        {
            EndQuestion(session, player.Id);
        }
        
        session.AddEvent(new QuestionAnswered
        {
            QuestionId = question.Id,
            PlayerId = player.Id,
            Correct = correct,
            Change = correct ? price : -price
        });
    }

    private static void HandleTimerExpired(Session session)
    {
        var state = session.GameState;
        if (state.Action.Kind == SessionActionKind.WaitIntent)
        {
            EndQuestion(session);
            return;
        }

        var question = session.GetSelectedQuestion();
        if (question == null) return;

        var events = new List<Event>();
        foreach (var player in state.Players.Where(x => state.Action.Actor != null
                 ? state.Action.Actor == x.Id
                 : !x.IsDisconnected))
        {
            if (player.Tried) continue;

            var price = GetQuestionPrice(player, session);
            if (question.QuestionType == QuestionType.NoRisk)
            {
                price = 0;
            }

            player.AnswerCorrect = false;
            player.Score -= price;
            player.Tried = true;
            events.Add(new QuestionAnswered
            {
                QuestionId = question.Id,
                PlayerId = player.Id,
                Correct = false,
                Change = -price
            });
        }

        if (state is { PreviousTimer: not null, Action.Actor: not null })
        {
            state.Action.Actor = null;
            state.Action.Kind = SessionActionKind.WaitIntent;
            state.Timer = state.PreviousTimer;
            state.PreviousTimer = null;
            state.Timer.Unpause();

            var candidates = state.Players.Where(x => x is { IsDisconnected: false, Tried: false }).ToArray();
            if (candidates.Length == 0)
            {
                EndQuestion(session);
            }
        }
        else if (question.AnswerType == AnswerType.Text &&
                 state.Players.Any(x => x is { IsDisconnected: false, AnswerCorrect: null }))
        {
            session.State = new JudgingState(session);
        }
        else
        {
            EndQuestion(session);
        }

        foreach (var @event in events)
        {
            session.AddEvent(@event);
        }
    }
    
    private static void EndQuestion(Session session, Guid? answeredBy = null)
    {
        var state = session.GameState;

        if (state.CurrentQuestion is { } questionId)
        {
            state.AnsweredQuestions.Add(questionId);
            session.RemainingQuestions.Remove(questionId);
            session.MarkThemeCompletion();
        }

        state.Action.Actor = null;
        state.Action.Target = answeredBy ?? state.Action.Target;
        state.Action.Kind = SessionActionKind.None;
        session.State = new DisplayingQuestionAnswerState(session);
        session.AddEvent(new QuestionFinished { QuestionId = state.CurrentQuestion });
    }

    private static int GetQuestionPrice(SessionPlayer player, Session session)
    {
        var question = session.GetSelectedQuestion();

        return player.BetAmount ?? session.GameState.QuestionPrice ?? question?.DisplayPrice ?? 0;
    }

    private static bool TryParseRightPoint(string? value, out double x, out double y, out double aspectRatio)
    {
        x = 0;
        y = 0;
        aspectRatio = 1;
        if (string.IsNullOrWhiteSpace(value)) return false;

        var parts = value.Split(',');
        if (parts.Length < 2 || parts.Length > 3) return false;
        if (!double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x)) return false;
        if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y)) return false;
        if (parts.Length == 3 && !double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out aspectRatio)) return false;

        return true;
    }

    private static bool TryParsePlayerPoint(string? value, out double x, out double y)
    {
        x = 0;
        y = 0;
        if (string.IsNullOrWhiteSpace(value)) return false;

        var parts = value.Split(',');
        if (parts.Length != 2) return false;
        if (!double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x)) return false;
        if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y)) return false;

        return true;
    }

    private static bool IsPointAnswerRight(double rightX, double rightY, double aspectRatio, double playerX, double playerY, double deviation)
    {
        if (aspectRatio > 0 && Math.Abs(aspectRatio - 1.0) > double.Epsilon)
        {
            rightX *= aspectRatio;
            playerX *= aspectRatio;
        }

        var dx = rightX - playerX;
        var dy = rightY - playerY;
        return Math.Sqrt(dx * dx + dy * dy) <= Math.Max(0.02, deviation);
    }
}
