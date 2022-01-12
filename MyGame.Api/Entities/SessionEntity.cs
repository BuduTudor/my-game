using MyGame.Api.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyGame.Api.Entities
{
    public class SessionEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? FinishedOn { get; set; }
        public string SessionJson { get; set; }

        [NotMapped]
        public GameSession Session => JsonConvert.DeserializeObject<GameSession>(SessionJson);
    }
}
