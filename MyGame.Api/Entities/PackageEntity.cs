using MyGame.Api.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyGame.Api.Entities
{
    public class PackageEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime UploadedOn { get; set; }
        public string Checksum { get; set; }
        public string PackageJson { get; set; }
        [NotMapped]
        public Package Package => JsonConvert.DeserializeObject<Package>(PackageJson);
    }
}
