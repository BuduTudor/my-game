namespace MyGame.Api.Models
{
    public class GameSessionRules
    {
        public int TimeToChooseQuestionByPlayers { get; set; } = 15;
        public int TimeToAnswerQuestion { get; set; } = 30;
        public int TimeToGiveSecretQuestionAway { get; set; } = 30;
        public int TimeToMakeABet { get; set; } = 30;
        public int TimeToSelectFinalTheme { get; set; } = 30;
        public int TimeToThinkOnFinalQuestion { get; set; } = 30;
        public bool NoPenaltyForWrongAnswer { get; set; } = false;
    }
}
