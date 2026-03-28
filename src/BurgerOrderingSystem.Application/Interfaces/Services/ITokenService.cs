using BurgerOrderingSystem.Application.Common;
using BurgerOrderingSystem.Domain.Entities;

namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface ITokenService
{
    AuthResult GenerateTokens(AppUser user);
    string GenerateRefreshToken();
}
