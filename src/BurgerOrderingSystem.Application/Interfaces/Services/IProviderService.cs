using BurgerOrderingSystem.Application.DTOs.Users;

namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface IProviderService
{
    Task<ProviderResponseDto> CreateProviderAsync(CreateProviderRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ProviderResponseDto>> GetProvidersAsync(CancellationToken cancellationToken = default);
}
