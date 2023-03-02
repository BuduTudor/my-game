namespace MyGame.Api.Models;

public class PackageTheme
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public List<PackageQuestion> Questions { get; set; } = new List<PackageQuestion>();
}
