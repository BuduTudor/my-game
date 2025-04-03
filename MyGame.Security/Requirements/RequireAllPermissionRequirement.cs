using Microsoft.AspNetCore.Authorization;

namespace MyGame.Security.Requirements;

internal class RequireAllPermissionRequirement : IAuthorizationRequirement
{
    public RequireAllPermissionRequirement(params string[] permissions)
    {
        Permissions = permissions.Distinct().ToHashSet();
    }

    public ISet<string> Permissions { get; }
}
