using BurgerOrderingSystem.Domain.Entities;

namespace BurgerOrderingSystem.Application.Interfaces.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<IReadOnlyCollection<Product>> GetAllWithProviderAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdWithProviderAsync(Guid id, CancellationToken cancellationToken = default);
}
