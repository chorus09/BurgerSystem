using AutoMapper;
using BurgerOrderingSystem.Application.DTOs.Users;
using BurgerOrderingSystem.Application.Interfaces;
using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Shared.Exceptions;

namespace BurgerOrderingSystem.Infrastructure.Services;

public class ProviderService(
    IAppUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IProviderService
{
    public async Task<ProviderResponseDto> CreateProviderAsync(CreateProviderRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await userRepository.EmailExistsAsync(request.Email, cancellationToken))
        {
            throw new ValidationAppException("Provider creation failed.", ["Email is already in use."]);
        }

        var provider = new Provider
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(request.Password),
            CompanyName = request.CompanyName
        };

        await userRepository.AddAsync(provider, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ProviderResponseDto>(provider);
    }

    public async Task<IReadOnlyCollection<ProviderResponseDto>> GetProvidersAsync(CancellationToken cancellationToken = default) =>
        mapper.Map<IReadOnlyCollection<ProviderResponseDto>>(await userRepository.GetProvidersAsync(cancellationToken));
}
