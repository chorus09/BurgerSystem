using AutoMapper;
using BurgerOrderingSystem.Application.DTOs.Users;
using BurgerOrderingSystem.Application.Interfaces;
using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Shared.Exceptions;

namespace BurgerOrderingSystem.Infrastructure.Services;

public class AdminService(
    IAppUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IAdminService
{
    public async Task<UserResponseDto> CreateAdminAsync(CreateAdminRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await userRepository.EmailExistsAsync(request.Email, cancellationToken))
        {
            throw new ValidationAppException("Admin creation failed.", ["Email is already in use."]);
        }

        var admin = new Admin
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(request.Password)
        };

        await userRepository.AddAsync(admin, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<UserResponseDto>(admin);
    }

    public async Task<IReadOnlyCollection<UserResponseDto>> GetAdminsAsync(CancellationToken cancellationToken = default) =>
        mapper.Map<IReadOnlyCollection<UserResponseDto>>(await userRepository.GetAdminsAsync(cancellationToken));
}
