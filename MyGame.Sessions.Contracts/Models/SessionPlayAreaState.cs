namespace MyGame.Sessions.Contracts.Models;

public enum SessionPlayAreaState
{
    Empty,
    PresentingRound,
    DisplayingQuestions,
    DisplayingSelectedQuestion,
    DisplayingSecretQuestionMessage,
    DisplayingNoRiskMessage,
    DisplayingNoQuestionMessage,
    DisplayingFinalResults
}