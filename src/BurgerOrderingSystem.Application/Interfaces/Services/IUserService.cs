using BurgerOrderingSystem.Application.DTOs.Users;

namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface IUserService
{
    Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UserResponseDto>> GetUsersAsync(CancellationToken cancellationToken = default);
}
