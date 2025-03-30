using MyGame.Api.Models;
using MyGame.Database.Entities;

namespace MyGame.Api.Extensions;

public static class UserExtensions
{
    public static GameSessionRules ToGameSessionRules(this UserEntity user)
    {
        return new GameSessionRules
        {
            NoPenaltyForWrongAnswer = user.NoPenaltyForWrongAnswer,
            TimeToAnswerQuestion = user.TimeToAnswerQuestion,
            TimeToChooseQuestionByPlayers = user.TimeToChooseQuestionByPlayers,
            TimeToGiveSecretQuestionAway = user.TimeToGiveSecretQuestionAway,
            TimeToMakeABet = user.TimeToMakeABet,
            TimeToSelectFinalTheme = user.TimeToSelectFinalTheme,
            TimeToThinkOnFinalQuestion = user.TimeToThinkOnFinalQuestion
        };
    }

    public static void UpdateFrom(this GameSessionParticipant participant, UserEntity user)
    {
        participant.NickName = user.NickName ?? user.Username;
        participant.Avatar = user.Avatar;
        participant.IsDisconnected = false;
    }
}
