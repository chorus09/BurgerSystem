using AutoMapper;
using BurgerOrderingSystem.Application.DTOs.Auth;
using BurgerOrderingSystem.Application.Interfaces;
using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Infrastructure.Settings;
using BurgerOrderingSystem.Shared.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BurgerOrderingSystem.Infrastructure.Services;

public class AuthService(
    IAppUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IOptions<JwtSettings> jwtOptions,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    public async Task<AuthResponseDto> RegisterUserAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await userRepository.EmailExistsAsync(request.Email, cancellationToken))
        {
            throw new ValidationAppException("Registration failed.", ["Email is already in use."]);
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(request.Password)
        };

        var authResult = tokenService.GenerateTokens(user);
        user.RefreshTokens.Add(new RefreshToken
        {
            Token = authResult.RefreshToken,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            AppUser = user
        });

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("User registered successfully: {Email}", user.Email);
        return BuildResponse(user, authResult);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken)
                   ?? throw new UnauthorizedAppException("Invalid credentials.");

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Failed login attempt for {Email}", request.Email);
            throw new UnauthorizedAppException("Invalid credentials.");
        }

        var authResult = tokenService.GenerateTokens(user);
        user.RefreshTokens.Add(new RefreshToken
        {
            Token = authResult.RefreshToken,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            AppUserId = user.Id
        });

        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation("User logged in successfully: {Email}", user.Email);
        return BuildResponse(user, authResult);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = (await FindUserByRefreshTokenAsync(request.RefreshToken, cancellationToken))
                   ?? throw new UnauthorizedAppException("Invalid refresh token.");

        var existingToken = user.RefreshTokens.First(x => x.Token == request.RefreshToken);
        if (!existingToken.IsActive)
        {
            throw new UnauthorizedAppException("Refresh token expired or revoked.");
        }

        existingToken.IsRevoked = true;
        existingToken.RevokedAtUtc = DateTime.UtcNow;

        var authResult = tokenService.GenerateTokens(user);
        user.RefreshTokens.Add(new RefreshToken
        {
            Token = authResult.RefreshToken,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            AppUserId = user.Id
        });

        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Refresh token exchanged for user {Email}", user.Email);
        return BuildResponse(user, authResult);
    }

    private async Task<AppUser?> FindUserByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        // repository kept intentionally simple; in production you may add a dedicated refresh token repository
        // and index-backed lookup.
        var admins = await userRepository.GetAdminsAsync(cancellationToken);
        foreach (var admin in admins)
        {
            var loaded = await userRepository.GetByIdAsync(admin.Id, cancellationToken);
            if (loaded?.RefreshTokens.Any(x => x.Token == refreshToken) == true) return loaded;
        }

        var users = await userRepository.GetUsersAsync(cancellationToken);
        foreach (var item in users)
        {
            var loaded = await userRepository.GetByIdAsync(item.Id, cancellationToken);
            if (loaded?.RefreshTokens.Any(x => x.Token == refreshToken) == true) return loaded;
        }

        var providers = await userRepository.GetProvidersAsync(cancellationToken);
        foreach (var provider in providers)
        {
            var loaded = await userRepository.GetByIdAsync(provider.Id, cancellationToken);
            if (loaded?.RefreshTokens.Any(x => x.Token == refreshToken) == true) return loaded;
        }

        return null;
    }

    private AuthResponseDto BuildResponse(AppUser user, BurgerOrderingSystem.Application.Common.AuthResult authResult)
    {
        var response = mapper.Map<AuthResponseDto>(user);
        response.AccessToken = authResult.AccessToken;
        response.RefreshToken = authResult.RefreshToken;
        response.AccessTokenExpiresAtUtc = authResult.AccessTokenExpiresAtUtc;
        return response;
    }
}
