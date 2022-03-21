namespace MyGame.Api.Models
{
    public class GameState
    {
        public Guid Id { get; set; }
        public GameStateParticipant Showman { get; set; }
        public GameStateRound Round { get; set; }
        public List<GameStateParticipant> Players { get; set; } = new List<GameStateParticipant>();
        public List<Guid> WrongAnswers { get; set; } = new List<Guid>();
        public int MaximumNumberOfPlayers { get; set; } = 1;
        public int CurrentRound { get; set; } = 1;
        public int TotalRounds { get; set; } = 1;
        public bool IsStarted { get; set; }
        public bool IsPaused { get; set; }
        public bool IsFinished { get; set; }
        public GameStateQuestionContent? CurrentQuestion { get; set; }
        public GameStateTimer? Timer { get; set; }
        public bool PresentingRound { get; set; }
        public Guid? UserSelectingPlayer { get; set; }
        public Guid? UserSelectingQuestion { get; set; }
        public Guid? UserAnsweringQuestion { get; set; }
        public bool ShowmanDeciding { get; set; }
        public bool DisplayingCorrectAnswer { get; set; }
        public bool DisplayingSponsoredMessage { get; set; }
        public Guid? UserMakingABet { get; set; }
        public int? BetPrice { get; set; }
        public Guid? UserRemovingTheme { get; set; }
        public bool BettingOnFinalRound { get; set; }
        public bool AnsweringFinalRound { get; set; }
        public Guid? UserAwaitingFinaleDecision { get; set; }
    }
}
