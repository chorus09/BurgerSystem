using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Domain.Common;
using BurgerOrderingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BurgerOrderingSystem.Infrastructure.Repositories;

public class Repository<T>(ApplicationDbContext context) : IRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext Context = context;

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Context.Set<T>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyCollection<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Context.Set<T>().AsNoTracking().ToListAsync(cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        await Context.Set<T>().AddAsync(entity, cancellationToken);

    public void Update(T entity) => Context.Set<T>().Update(entity);
    public void Remove(T entity) => Context.Set<T>().Remove(entity);
}
