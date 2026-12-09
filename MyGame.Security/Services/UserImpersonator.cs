using MyGame.Security.Contracts.Models;
using MyGame.Security.Contracts.Services;

namespace MyGame.Security.Services;

public class UserImpersonator : IDisposable
{
    private static readonly AsyncLocal<UserContextData?> ImpersonatedUser = new();

    public UserImpersonator(UserContextData? userContext)
    {
        ImpersonatedUser.Value = userContext;
    }

    public static UserContextData? Value => ImpersonatedUser.Value;

    public void Dispose()
    {
        ImpersonatedUser.Value = null;
        GC.SuppressFinalize(this);
    }
}
