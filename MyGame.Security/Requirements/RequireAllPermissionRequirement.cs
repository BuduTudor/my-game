using Microsoft.AspNetCore.Authorization;

namespace MyGame.Security.Requirements;

internal class RequireAllPermissionRequirement(params string[] permissions) : IAuthorizationRequirement
{
    public ISet<string> Permissions { get; } = permissions.Distinct().ToHashSet();
}
