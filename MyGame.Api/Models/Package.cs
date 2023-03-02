namespace MyGame.Api.Models;

public class Package
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<PackageRound> Rounds { get; set; } = new List<PackageRound>();
}
