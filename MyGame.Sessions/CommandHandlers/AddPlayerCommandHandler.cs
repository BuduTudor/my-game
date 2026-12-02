using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class AddPlayerCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IUserContext userContext) : BaseSessionCommandHandler<AddPlayerCommand>(gameSessionStorage, userContext);