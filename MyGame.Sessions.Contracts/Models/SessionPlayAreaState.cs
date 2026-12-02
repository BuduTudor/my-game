namespace MyGame.Sessions.Contracts.Models;

public enum SessionPlayAreaState
{
    Empty,
    PresentingRound,
    SelectingQuestion,
    DisplayingSelectedQuestion,
    DisplayingSecretQuestionMessage,
    DisplayingNoRiskMessage,
    DisplayingNoQuestionMessage,
    DisplayingFinalResults
}