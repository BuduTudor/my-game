namespace MyGame.Api.Models
{
    public class GameSession
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool RequiresSave { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? FinishedOn { get; set; }
        public DateTime? PausedAt { get; set; }
        public DateTime LastSavedOn { get; set; }
        public bool IsStarted { get; set; }
        public GameSessionRules Rules { get; set; }
        public GameSessionParticipant Showman { get; set; }
        public int MaximumNumberOfPlayers { get; set; }
        public List<GameSessionParticipant> Players { get; set; } = new List<GameSessionParticipant>();
        public List<GameSessionRound> Rounds { get; set; } = new List<GameSessionRound>();
        public List<Guid> WrongAnswers { get; set; } = new List<Guid>();
        public int CurrentRound { get; set; } = 1;
        public GameSessionCurrentQuestion? CurrentQuestion { get; set; }
        public Guid? LastQuestionSelectedBy { get; set; }
        public GameSessionTimer? Timer { get; set; }
        public GameSessionTimer? PreviousTimer { get; set; }
        public bool PresentingRound { get; set; }
        public Guid? UserSelectingQuestion { get; set; }
        public Guid? UserSelectingPlayer { get; set; }
        public Guid? UserAnsweringQuestion { get; set; }
        public bool ShowmanDeciding { get; set; }
        public bool DisplayingCorrectAnswer { get; set; }
        public bool DisplayingSponsoredMessage { get; set; }
        public Guid? UserMakingABet { get; set; }
        public Guid? UserRemovingTheme { get; set; }
        public bool BettingOnFinalRound { get; set; }
        public bool AnsweringFinalRound { get; set; }
        public bool DisplayingSelectedQuestion { get; set; }
        public Guid? UserAwaitingFinaleDecision { get; set; }
        public bool IsFinalRound => Rounds[CurrentRound - 1].IsFinal;

        public (GameSessionTheme?, GameSessionQuestion?) FindQuestion(Guid questionId)
        {
            foreach (var theme in Rounds[CurrentRound - 1].Themes)
            {
                foreach (var question in theme.Questions)
                {
                    if (question.Id == questionId)
                    {
                        return (theme, question);
                    }
                }
            }

            return (null, null);
        }

        public void MarkCurrentQuestionAsComplete()
        {
            if (CurrentQuestion == null) return;

            var (theme, question) = FindQuestion(CurrentQuestion.Id);
            if (question != null)
            {
                question.IsComplete = true;
            }
            if (theme != null && theme.Questions.All(x => x.IsComplete))
            {
                theme.IsRemoved = true;
            }
        }

        public Guid? GetNextFinaleUser()
        {
            if (!IsFinalRound) return null;

            var players = Players.Where(x => x.CurrentScore > 0 && !x.DecisionTakenInFinale && !x.IsDisconnected).ToList();
            if (!players.Any()) return null;

            players[0].DecisionTakenInFinale = true;
            return players[0].Id;
        }
    }
}
