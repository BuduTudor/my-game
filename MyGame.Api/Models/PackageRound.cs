namespace MyGame.Api.Models;

public class PackageRound
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<PackageTheme> Themes { get; set; } = new List<PackageTheme>();
    public bool IsFinal { get; set; }
}
