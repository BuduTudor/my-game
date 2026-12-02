using MyGame.Database.Models;

namespace MyGame.Database.Entities;

public class PackageEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
    public required string UploadedPath { get; set; }
    public PackageProcessingStatus ProcessingStatus { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; }
    public string? ProcessingMessage { get; set; }
    public string? ProcessedPath { get; set; }
    public required string Checksum { get; set; }
    public string? PackageJson { get; set; }
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;
    public ICollection<SessionEntity> Sessions { get; set; } = [];
}
