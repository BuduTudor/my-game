namespace MyGame.Sessions.Contracts.Responses;

public class SessionPlayerStatistics
{
    public Guid PlayerId { get; set; }
    public required string Name { get; set; }
    public string? Avatar { get; set; }
    public int CorrectAnswers { get; set; }
    public int IncorrectAnswers { get; set; }
    public int PointsGained { get; set; }
    public int PointsLost { get; set; }
    public int FinalScore { get; set; }
    public int ShowmanAdjustment { get; set; }
}
