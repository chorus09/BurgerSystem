using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Application.Interfaces.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<IReadOnlyCollection<Order>> GetAllDetailedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Order>> GetByProviderIdAsync(Guid providerId, CancellationToken cancellationToken = default);
    Task<Order?> GetDetailedByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
