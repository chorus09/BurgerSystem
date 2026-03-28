using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BurgerOrderingSystem.Infrastructure.Repositories;

public class ProductRepository(ApplicationDbContext context) : Repository<Product>(context), IProductRepository
{
    public async Task<IReadOnlyCollection<Product>> GetAllWithProviderAsync(CancellationToken cancellationToken = default) =>
        await Context.Products.AsNoTracking().Include(x => x.Provider).OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public async Task<Product?> GetByIdWithProviderAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Context.Products.Include(x => x.Provider).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
