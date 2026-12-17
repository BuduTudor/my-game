using MyGame.Packages.Contracts.Models;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:choosing-question-price:v1")]
public class ChoosingQuestionPriceState : CommonSessionState
{
    public ChoosingQuestionPriceState()
    {
    }

    public ChoosingQuestionPriceState(Session session)
    {
        var state = session.GameState;
        state.Action.Kind = SessionActionKind.ChoosePrice;
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToGiveSecretQuestionAway));
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not SubmitQuestionPriceCommand submitQuestionPriceCommand) return;

        var state = session.GameState;
        if (state.RunningState != SessionRunningState.Running ||
            state.Action is not { Kind: SessionActionKind.ChoosePrice, Actor: { } actorId } ||
            actorId != userContext.Id) return;

        if (session.GetSelectedQuestion() is not { } question ||
            !IsPriceInSet(question, submitQuestionPriceCommand.Price)) return;

        ChoosePrice(session, question, submitQuestionPriceCommand.Price);
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        if (session.GetSelectedQuestion() is not { PriceNumberSet.Step: > 0 } question) return;

        ChoosePrice(session, question, question.PriceNumberSet?.Minimum ?? question.DisplayPrice);
    }

    private static void ChoosePrice(Session session, PackageQuestion question, int price)
    {
        var state = session.GameState;
        state.Action.Kind = SessionActionKind.Answer;
        state.QuestionPrice = price;
        session.State = new DisplayingSelectedQuestionState(session);
        session.AddEvent(new QuestionPriceChosen
        {
            QuestionId = question.Id,
            Price = price
        });
    }

    private static bool IsPriceInSet(PackageQuestion question, int price)
    {
        var set = question.PriceNumberSet;
        if (set == null) return false;
        
        if (set.Step == 0) return price == set.Minimum || price == set.Maximum;
        
        return price >= set.Minimum && price <= set.Maximum && (price - set.Minimum) % set.Step == 0;
    }
}
