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

    public DisplayingSelectedQuestionState()
    {
    }
    
    public DisplayingSelectedQuestionState(Session session)
    {
        var state = session.GameState;
        foreach (var player in state.Players)
        {
            player.ClearQuestionStatus();
        }
        state.PlayAreaState = SessionPlayAreaState.DisplayingSelectedQuestion;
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

            var picked = candidates[RandomNumberGenerator.GetInt32(0, candidates.Count)];
            state.Action.Kind = SessionActionKind.Answer;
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

    private static void HandleAnswerCorrectness(Session session, bool isCorrect, IUserContext userContext)
    {
        if (!IsShowman(session, userContext) ||
            session.GameState.RunningState != SessionRunningState.Running) return;

        if (session.GameState.Action is not { Kind: SessionActionKind.Answer, Actor: { } actorId }) return;

        var answeringPlayer = session.GameState.Players.FirstOrDefault(x => x.Id == actorId);
        if (answeringPlayer == null) return;

        answeringPlayer.Tried = true;
        answeringPlayer.HasIntention = false;

        if (!session.Questions.TryGetValue(session.GameState.CurrentQuestion ?? Guid.Empty, out var question)) return;

        var price = GetQuestionPrice(answeringPlayer, session);

        if (isCorrect)
        {
            answeringPlayer.AnswerCorrect = true;
            answeringPlayer.Score += price;
            EndQuestion(session, answeringPlayer.Id);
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
            answeringPlayer.AnswerCorrect = false;
            answeringPlayer.Score -= price;
            if (question.QuestionType == QuestionType.WithSecret ||
                question.QuestionType == QuestionType.WithSecretAndCostAnnouncedBeforeGiving ||
                question.QuestionType == QuestionType.WithSecretWithoutQuestion ||
                question.QuestionType == QuestionType.WithStake ||
                question.QuestionType == QuestionType.NoRisk ||
                !session.GameState.Players.Any(x => x is { IsDisconnected: false, Tried: false } && x.Id != answeringPlayer.Id))
            {
                EndQuestion(session);
            }
            else
            {
                session.GameState.Action.Actor = null;
                session.GameState.Action.Kind = SessionActionKind.WaitIntent;
                session.GameState.Action.LastIntentAt = null;
                session.GameState.Timer = session.GameState.PreviousTimer ?? SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
                session.GameState.Timer.Unpause();
                session.GameState.PreviousTimer = null;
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

    private static void HandleAnswer(Session session, SubmitAnswerCommand command, IUserContext userContext)
    {
        var state = session.GameState;
        if (state.RunningState != SessionRunningState.Running) return;
        
        var player = state.Players.FirstOrDefault(x => x.Id == userContext.Id);
        var question = session.GetSelectedQuestion();
        
        var connectedPlayers = session.GameState.Players
            .Where(x => !x.IsDisconnected)
            .ToArray();
        if (player is not { Tried: false } ||
            question == null ||
            session.GameState.Action.Kind != SessionActionKind.Answer ||
            (state.Action.Actor != null && state.Action.Actor != player.Id)) return;

        if (question.AnswerType == AnswerType.Text)
        {
            player.Tried = true;
            player.WrittenAnswer = command.Text;
            session.AddEvent(new PlayerHasSentWrittenAnswer
                { QuestionId = question.Id, PlayerId = player.Id, Answer = command.Text });
            if (connectedPlayers.All(x => x.Tried))
            {
                // TODO: Proceed to judging
            }
            return;
        }

        var price = GetQuestionPrice(player, session);
        var correct = false;
        if (question.AnswerType == AnswerType.Number)
        {
            if (command.Option == null) return;
            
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
            var correctOptionIndex = -1;
            for (var i = 0; i < question.AnswerOptions.Count; ++i)
            {
                if (question.RightAnswer == question.AnswerOptions[i].Name)
                {
                    correctOptionIndex = i;
                    break;
                }
            }

            if (correctOptionIndex == -1)
            {
                var userOptionIndex = command.Option ?? -1;
                correct = userOptionIndex == correctOptionIndex;
            }
            else
            {
                price = 0;
            }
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

        if (question.IsForAll() && connectedPlayers.All(x => x.Tried))
        {
            EndQuestion(session);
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
        else if (question.QuestionType is QuestionType.NoRisk or
                 QuestionType.WithSecret or
                 QuestionType.WithSecretAndCostAnnouncedBeforeGiving or
                 QuestionType.WithSecretWithoutQuestion or
                 QuestionType.WithStake)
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
        if (session.GameState.Action.Kind == SessionActionKind.WaitIntent)
        {
            EndQuestion(session);
            return;
        }

        var question = session.GetSelectedQuestion();
        if (question == null) return;

        var events = new List<Event>();
        foreach (var player in session.GameState.Players.Where(x => session.GameState.Action.Actor != null
                 ? session.GameState.Action.Actor == x.Id
                 : !x.IsDisconnected))
        {
            if (player.Tried) continue;

            var price = GetQuestionPrice(player, session);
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

        if (session.GameState is { PreviousTimer: not null, Action.Actor: not null })
        {
            session.GameState.Action.Actor = null;
            session.GameState.Action.Kind = SessionActionKind.WaitIntent;
            session.GameState.Timer = session.GameState.PreviousTimer;
            session.GameState.PreviousTimer = null;
            session.GameState.Timer.Unpause();

            var candidates = session.GameState.Players.Where(x => x is { IsDisconnected: false, Tried: false }).ToArray();
            if (candidates.Length == 0)
            {
                EndQuestion(session);
            }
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
            MarkThemeCompletion(session);
        }

        state.Action.Actor = null;
        state.Action.Target = answeredBy ?? state.Action.Target;
        state.Action.Kind = SessionActionKind.None;
        session.State = new DisplayingQuestionAnswerState(session);
        session.AddEvent(new QuestionFinished { QuestionId = state.CurrentQuestion });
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

    private static int GetQuestionPrice(SessionPlayer player, Session session)
    {
        var question = session.GetSelectedQuestion();
        if (question is { QuestionType: QuestionType.NoRisk })
            return 0;

        return player.BetAmount ?? session.GameState.QuestionPrice ?? question?.DisplayPrice ?? 0;
    }
}
