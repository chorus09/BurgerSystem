using System.Security.Claims;
using BurgerOrderingSystem.Application.Common;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace BurgerOrderingSystem.Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public CurrentUser GetCurrentUser()
    {
        var user = httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            return new CurrentUser();
        }

        var userIdClaim = user.FindFirst("userId")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var email = user.FindFirst("email")?.Value ?? user.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        var roleValue = user.FindFirst("role")?.Value ?? user.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

        Enum.TryParse<Role>(roleValue, true, out var role);
        Guid.TryParse(userIdClaim, out var userId);

        return new CurrentUser
        {
            IsAuthenticated = true,
            UserId = userId,
            Email = email,
            Role = role
        };
    }
}
