using MyGame.Api.Models;

namespace MyGame.Api.Services
{
    public interface IGameRoundCreator
    {
        GameSessionRound Create(PackageRound round, int index, Guid packageId);
    }
}
