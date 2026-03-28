using BurgerOrderingSystem.Application.Common;
using BurgerOrderingSystem.Application.DTOs.Auth;

namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterUserAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);
}
