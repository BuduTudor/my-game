using MyGame.Api.Models;
using Newtonsoft.Json;

namespace MyGame.Api.Entities
{
    public class PackageEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid UploadedByUserId { get; set; }
        public UserEntity UploadedByUser { get; set; }
        public DateTime UploadedOn { get; set; }
        public string Checksum { get; set; } = string.Empty;
        public string PackageJson { get; set; } = string.Empty;
        public Package Package => JsonConvert.DeserializeObject<Package>(PackageJson)
            ?? throw new ArgumentException("Invalid Package Json");
        public ICollection<SessionEntity> Sessions { get; set; } = new List<SessionEntity>();
    }
}
