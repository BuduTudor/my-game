namespace MyGame.Database.Entities;

public class PackageEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid UploadedByUserId { get; set; }
    public UserEntity UploadedByUser { get; set; }
    public DateTime UploadedOn { get; set; }
    public string Checksum { get; set; } = string.Empty;
    public string PackageJson { get; set; } = string.Empty;
    public ICollection<SessionEntity> Sessions { get; set; } = [];
}
