namespace MyGame.Api.Commands
{
    public class CreateGameSessionCommand
    {
        public Guid ShowmanId { get; set; }
        public string Name { get; set; }
        public int MaximumNumberOfPlayers { get; set; }
        public Guid PackageId { get; set; }
    }
}
