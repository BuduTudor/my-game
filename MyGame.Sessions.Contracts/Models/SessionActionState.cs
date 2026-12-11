namespace MyGame.Sessions.Contracts.Models;

public enum SessionActionState
{
    None,
    SelectingPlayer,
    SelectingQuestion,
    WaitingForPlayerToChooseToAnswer,
    AnsweringQuestion
}