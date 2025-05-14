using MyGame.Security.Contracts.Services;

namespace MyGame.Security.Services;

public class UserImpersonator : IDisposable
{
    private static readonly AsyncLocal<ImpersonatedUserContext?> ImpersonatedUser = new();

    public UserImpersonator(ImpersonatedUserContext? userContext)
    {
        ImpersonatedUser.Value = userContext;
    }

    public static ImpersonatedUserContext? Value => ImpersonatedUser.Value;

    public void Dispose()
    {
        ImpersonatedUser.Value = null;
        GC.SuppressFinalize(this);
    }
}
