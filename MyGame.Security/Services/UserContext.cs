using Microsoft.AspNetCore.Http;
using MyGame.Infrastructure.Exceptions;
using MyGame.Security.Contracts.Services;
using System.Security.Claims;

namespace MyGame.Security.Services;

internal class UserContext : IUserContext
{
    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        var impersonatedUser = UserImpersonator.Value;
        if (impersonatedUser != null)
        {
            Id = impersonatedUser.Id;
            Username = impersonatedUser.Username;
        }
        else
        {
            Id = Guid.TryParse(GetClaim(httpContextAccessor, ClaimTypes.NameIdentifier), out var id)
               ? id
               : throw new UnauthorizedException();

            Username = GetClaim(httpContextAccessor, ClaimTypes.Name) ?? throw new UnauthorizedException();
        }
    }

    public Guid Id { get; }

    public string Username { get; }

    private static string? GetClaim(IHttpContextAccessor httpContextAccessor, string claimName) =>
        httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(x => x.Type == claimName)?.Value;
}
