using Microsoft.AspNetCore.Http;
using MyGame.Security.Contracts.Services;
using System.Security.Claims;

namespace MyGame.Security.Services;

public class UserContext : IUserContext
{
    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        Id = Guid.TryParse(GetClaim(httpContextAccessor, ClaimTypes.NameIdentifier), out var id)
            ? id
            : Guid.Empty;

        Username = GetClaim(httpContextAccessor, ClaimTypes.Name) ?? string.Empty;
    }

    public Guid Id { get; }

    public string Username { get; }

    private static string? GetClaim(IHttpContextAccessor httpContextAccessor, string claimName) =>
        httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(x => x.Type == claimName)?.Value;
}
