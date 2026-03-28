using BurgerOrderingSystem.Application.DTOs.Users;

namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface IAdminService
{
    Task<UserResponseDto> CreateAdminAsync(CreateAdminRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UserResponseDto>> GetAdminsAsync(CancellationToken cancellationToken = default);
}
