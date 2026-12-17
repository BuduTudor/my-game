using MyGame.Packages.Contracts.Models;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Contracts.Extensions;

public static class QuestionExtensions
{
    public static SessionActionKind GetActionKind(this PackageQuestion question)
    {
        return (question.AnswerType, question.QuestionType) switch
        {
            (AnswerType.Number, _) => SessionActionKind.WriteAnswer,
            (AnswerType.Point, _) => SessionActionKind.WriteAnswer,
            (AnswerType.Selection, _) => SessionActionKind.ChooseOption,
            (AnswerType.Text, QuestionType.ForAll) => SessionActionKind.WriteAnswer,
            (AnswerType.Text, QuestionType.WithStakeForAll) => SessionActionKind.WriteAnswer,
            _ => SessionActionKind.Answer
        };
    }
}