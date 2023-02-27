using System.ComponentModel.DataAnnotations;

namespace MyGame.Api.Entities
{
    public class SessionEntity
    {
        public Guid Id { get; set; }
        public Guid PackageId { get; set; }
        public PackageEntity Package { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public DateTime? FinishedOn { get; set; }
        public int MaximumNumberOfPlayers { get; set; }
        public int CurrentRound { get; set; }
        public int TotalRounds { get; set; }
        public Guid ShowmanId { get; set; }
        public UserEntity Showman { get; set; }
        public ICollection<UserEntity> Players { get; set; } = new List<UserEntity>();
        public SessionStateEntity State { get; set; }
    }
}
