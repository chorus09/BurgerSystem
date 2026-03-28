using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BurgerOrderingSystem.Infrastructure.Repositories;

public class OrderRepository(ApplicationDbContext context) : Repository<Order>(context), IOrderRepository
{
    public async Task<IReadOnlyCollection<Order>> GetAllDetailedAsync(CancellationToken cancellationToken = default) =>
        await BuildQuery().OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await BuildQuery().Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Order>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default) =>
        await BuildQuery().Where(x => x.ProviderId == providerId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);

    public async Task<Order?> GetDetailedByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await BuildQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    private IQueryable<Order> BuildQuery() => Context.Orders
        .Include(x => x.User)
        .Include(x => x.Provider)
        .Include(x => x.OrderItems)
        .AsQueryable();
}
