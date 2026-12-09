using MyGame.Infrastructure.Exceptions;
using MyGame.Security.Contracts.Models;
using MyGame.Security.Contracts.Services;

namespace MyGame.Security.Services;

internal class UserContextProvider : IUserContext
{
    private static readonly AsyncLocal<UserContextData?> Context = new();

    public static void Set(UserContextData data)
    {
        Context.Value = data;
    }

    public static void Clear()
    {
        Context.Value = null;
    }
    
    public Guid Id => UserImpersonator.Value?.Id ?? Context?.Value?.Id ?? throw new UnauthorizedException();

    public string Username => UserImpersonator.Value?.Username ?? Context?.Value?.Username ?? throw new UnauthorizedException();
}
