using MyGame.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace MyGame.Api.Entities
{
    public class UserEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string? NickName { get; set; }
        public string? Avatar { get; set; }
        public int TimeToChooseQuestionByPlayers { get; set; } = 15;
        public int TimeToAnswerQuestion { get; set; } = 30;
        public int TimeToGiveSecretQuestionAway { get; set; } = 30;
        public int TimeToMakeABet { get; set; } = 30;
        public int TimeToSelectFinalTheme { get; set; } = 30;
        public int TimeToThinkOnFinalQuestion { get; set; } = 30;
        public bool NoPenaltyForWrongAnswer { get; set; } = false;
    }
}
