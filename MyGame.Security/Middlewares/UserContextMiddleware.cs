using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using MyGame.Infrastructure.Exceptions;
using MyGame.Security.Contracts.Models;
using MyGame.Security.Services;

namespace MyGame.Security.Middlewares;

public class UserContextMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            if ((context.User.Identity?.IsAuthenticated ?? false) && Guid.TryParse(GetClaim(context, ClaimTypes.NameIdentifier), out var id))
            {
                UserContextProvider.Set(new UserContextData
                {
                    Id = id,
                    Username = GetClaim(context, ClaimTypes.Name) ?? throw new UnauthorizedException()
                });
            }
        
            await next(context);
        }
        finally
        {
            UserContextProvider.Clear();
        }
    }
    
    private static string? GetClaim(HttpContext context, string claimName) =>
        context.User.Claims.FirstOrDefault(x => x.Type == claimName)?.Value;
}