using System.Security.Claims;

namespace Shared.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserIdOrThrow(this ClaimsPrincipal principal)
    {
        var claimValue = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(claimValue, out var userId))
        {
            throw new InvalidOperationException("User ID is missing or invalid");
        }

        return userId;
    }

    public static Guid? GetUserIdOrDefault(this ClaimsPrincipal principal)
        => principal.Identity?.IsAuthenticated == true ? principal.GetUserIdOrThrow() : null;
}
