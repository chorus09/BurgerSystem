using BurgerOrderingSystem.Domain.Entities;

namespace BurgerOrderingSystem.Application.Interfaces.Repositories;

public interface IAppUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<AppUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task AddAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Admin>> GetAdminsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<User>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Provider>> GetProvidersAsync(CancellationToken cancellationToken = default);
}
