namespace MyGame.Packages.Contracts.Responses;

public class PackageDetails
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<PackageRoundDetails> Rounds { get; set; } = [];
    public DateTimeOffset UploadedOn { get; set; }
    public string UploadedBy { get; set; } = string.Empty;
    public string? Avatar { get; set; }
}

public class PackageRoundDetails
{
    public string Name { get; set; } = string.Empty;
    public List<string> Themes { get; set; } = [];
}
