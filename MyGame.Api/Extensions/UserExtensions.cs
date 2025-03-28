using MyGame.Api.Models;
using MyGame.Database.Entities;

namespace MyGame.Api.Extensions;

public static class UserExtensions
{
    public static ProfileInfo ToProfileInfo(this UserEntity user)
    {
        return new ProfileInfo
        {
            Id = user.Id,
            Username = user.Username,
            NickName = user.NickName,
            Avatar = user.Avatar,
            Language = user.Language,
            NoPenaltyForWrongAnswer = user.NoPenaltyForWrongAnswer,
            TimeToAnswerQuestion = user.TimeToAnswerQuestion,
            TimeToChooseQuestionByPlayers = user.TimeToChooseQuestionByPlayers,
            TimeToGiveSecretQuestionAway = user.TimeToGiveSecretQuestionAway,
            TimeToMakeABet = user.TimeToMakeABet,
            TimeToSelectFinalTheme = user.TimeToSelectFinalTheme,
            TimeToThinkOnFinalQuestion = user.TimeToThinkOnFinalQuestion
        };
    }

    public static void Apply(this UserEntity user, ProfileInfo profileInfo)
    {
        user.NickName = profileInfo.NickName;
        user.Avatar = profileInfo.Avatar;
        user.Language = profileInfo.Language;
        user.NoPenaltyForWrongAnswer = profileInfo.NoPenaltyForWrongAnswer;
        user.TimeToAnswerQuestion = profileInfo.TimeToAnswerQuestion;
        user.TimeToChooseQuestionByPlayers = profileInfo.TimeToChooseQuestionByPlayers;
        user.TimeToGiveSecretQuestionAway = profileInfo.TimeToGiveSecretQuestionAway;
        user.TimeToMakeABet = profileInfo.TimeToMakeABet;
        user.TimeToSelectFinalTheme = profileInfo.TimeToSelectFinalTheme;
        user.TimeToThinkOnFinalQuestion = profileInfo.TimeToThinkOnFinalQuestion;
    }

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
