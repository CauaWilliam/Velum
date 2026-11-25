using System.Security.Claims;

namespace Velum.Utils;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var userGuid)) throw new InvalidOperationException("ID do usuario invalido");
        
        return userGuid;
    }
}