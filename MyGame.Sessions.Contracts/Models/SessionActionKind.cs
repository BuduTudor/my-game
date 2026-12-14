namespace MyGame.Sessions.Contracts.Models;

public enum SessionActionKind
{
    None,
    SelectPlayer,
    SelectQuestion,
    WaitIntent,
    Answer,
    Bet,
    ChooseOption,
    WriteAnswer,
    Decide,
    ChoosePrice
}
