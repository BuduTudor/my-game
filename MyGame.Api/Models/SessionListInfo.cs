namespace MyGame.Api.Models
{
    public class SessionListInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? FinishedOn { get; set; }
        public bool CanJoin { get; set; }
    }
}
