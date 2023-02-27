namespace MyGame.Api.Models;

public class PackageDetailsInfo
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<PackageRoundDetailsInfo> Rounds { get; set; } = new List<PackageRoundDetailsInfo>();
    public DateTimeOffset UploadedOn { get; set; }
    public string UploadedBy { get; set; } = string.Empty;
    public string? Avatar { get; set; }
}

public class PackageRoundDetailsInfo
{
    public string Name { get; set; } = string.Empty;
    public List<string> Themes { get; set; } = new List<string>();
}