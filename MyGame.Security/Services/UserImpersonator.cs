using MyGame.Security.Contracts.Services;

namespace MyGame.Security.Services;

public class UserImpersonator : IDisposable
{
    private static readonly AsyncLocal<ImpersonatedUserContext?> ImpersoantedUser = new();

    public UserImpersonator(ImpersonatedUserContext userContext)
    {
        ImpersoantedUser.Value = userContext;
    }

    public static ImpersonatedUserContext? Value => ImpersoantedUser.Value;

    public void Dispose()
    {
        ImpersoantedUser.Value = null;
        GC.SuppressFinalize(this);
    }
}
