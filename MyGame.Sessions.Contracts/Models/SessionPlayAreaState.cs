namespace MyGame.Sessions.Contracts.Models;

public enum SessionPlayAreaState
{
    Empty,
    PresentingRound,
    DisplayingQuestions,
    DisplayingSelectedQuestion,
    DisplayingAnswer,
    DisplayingSecretQuestionMessage,
    DisplayingNoRiskMessage,
    DisplayingNoQuestionMessage,
    DisplayingFinalResults,
    Betting,
    DisplayingPlayerAnswer,
    RemovingFinalThemes
}