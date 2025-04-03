using Microsoft.AspNetCore.Authorization;

namespace MyGame.Security.Requirements;

internal class RequireAllPermissionRequirementHandler : AuthorizationHandler<RequireAllPermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RequireAllPermissionRequirement requirement)
    {
        if (requirement.Permissions.All(x => context.User.HasClaim(y => y.Type == "permission" && y.Value == x)))
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }

        return Task.CompletedTask;
    }
}
