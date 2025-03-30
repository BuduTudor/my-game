using MyGame.Api.Models;
using MyGame.Packages.Models;

namespace MyGame.Api.Services;

public interface IGameRoundCreator
{
    GameSessionRound Create(PackageRound round, int index, Guid packageId);
}
