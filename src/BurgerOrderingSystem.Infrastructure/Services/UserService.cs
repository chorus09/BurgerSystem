using AutoMapper;
using BurgerOrderingSystem.Application.DTOs.Users;
using BurgerOrderingSystem.Application.Interfaces;
using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Shared.Exceptions;

namespace BurgerOrderingSystem.Infrastructure.Services;

public class UserService(
    IAppUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IUserService
{
    public async Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await userRepository.EmailExistsAsync(request.Email, cancellationToken))
        {
            throw new ValidationAppException("User creation failed.", ["Email is already in use."]);
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(request.Password)
        };

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<UserResponseDto>(user);
    }

    public async Task<IReadOnlyCollection<UserResponseDto>> GetUsersAsync(CancellationToken cancellationToken = default) =>
        mapper.Map<IReadOnlyCollection<UserResponseDto>>(await userRepository.GetUsersAsync(cancellationToken));
}
