namespace MyGame.Database.Entities;

public class UserEntity
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? NickName { get; set; }
    public string? Avatar { get; set; }
    public string Language { get; set; } = "en";
    public int TimeToChooseQuestionByPlayers { get; set; } = 15;
    public int TimeToAnswerQuestion { get; set; } = 30;
    public int TimeToGiveSecretQuestionAway { get; set; } = 30;
    public int TimeToMakeABet { get; set; } = 30;
    public int TimeToSelectFinalTheme { get; set; } = 30;
    public int TimeToThinkOnFinalQuestion { get; set; } = 30;
    public bool NoPenaltyForWrongAnswer { get; set; } = false;

    public ICollection<SessionEntity> ShowmanSessions { get; set; } = new List<SessionEntity>();
    public ICollection<SessionEntity> PlayerSessions { get; set; } = new List<SessionEntity>();
    public ICollection<PackageEntity> Packages { get; set; } = new List<PackageEntity>();

    public string DisplayName => NickName ?? Username;
}
