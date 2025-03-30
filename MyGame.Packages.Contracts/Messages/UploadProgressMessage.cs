namespace MyGame.Packages.Contracts.Messages;

public class UploadProgressMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PackageId { get; set; }
    public required string Message { get; set; }
    public object? Parameters { get; set; }
}
