using System.Security.Claims;
using ProjectManagement.Application.Exceptions;

namespace ProjectManagement.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var id))
        {
            throw new UnauthorizedAccessAppException("Authenticated user id is missing or invalid.");
        }

        return id;
    }
}
