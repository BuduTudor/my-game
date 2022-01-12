using System.Security.Claims;

namespace MyGame.Api.Extensions
{
    public static class ClaimsExtensions
    {
        public static Guid? GetId(this ClaimsPrincipal user)
        {
            var idClaim = user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            if (idClaim == null) return null;

            if (Guid.TryParse(idClaim.Value, out Guid id)) return id;

            return null;
        }
    }
}
