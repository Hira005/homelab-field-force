using System.Security.Claims;
using HomeLab.Api.Middleware;

namespace HomeLab.Api.Controllers;

public static class ClaimsExtensions
{
    /// <summary>The id of the logged-in user, read from the token.</summary>
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var sub = principal.FindFirst("sub")?.Value;
        return int.TryParse(sub, out var id)
            ? id
            : throw new AppException(401, "You are not logged in");
    }
}
