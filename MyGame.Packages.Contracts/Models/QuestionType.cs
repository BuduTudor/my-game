namespace MyGame.Packages.Contracts.Models;

public enum QuestionType
{
    Standard,
    WithButton,
    WithStake,
    WithSecret,
    WithSecretAndCostAnnouncedBeforeGiving,
    WithSecretWithoutQuestion,
    NoRisk,
    ForAll,
    WithStakeForAll,
    Other
}