using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BurgerOrderingSystem.Infrastructure.Repositories;

public class AppUserRepository(ApplicationDbContext context) : IAppUserRepository
{
    public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await context.AppUsers.Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower(), cancellationToken);

    public async Task<AppUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.AppUsers.Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
        await context.AppUsers.AnyAsync(x => x.Email.ToLower() == email.ToLower(), cancellationToken);

    public async Task AddAsync(AppUser user, CancellationToken cancellationToken = default) =>
        await context.AppUsers.AddAsync(user, cancellationToken);

    public async Task<IReadOnlyCollection<Admin>> GetAdminsAsync(CancellationToken cancellationToken = default) =>
        await context.Admins.AsNoTracking().OrderBy(x => x.CreatedAtUtc).ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<User>> GetUsersAsync(CancellationToken cancellationToken = default) =>
        await context.Users.AsNoTracking().OrderBy(x => x.CreatedAtUtc).ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Provider>> GetProvidersAsync(CancellationToken cancellationToken = default) =>
        await context.Providers.AsNoTracking().OrderBy(x => x.CreatedAtUtc).ToListAsync(cancellationToken);
}
