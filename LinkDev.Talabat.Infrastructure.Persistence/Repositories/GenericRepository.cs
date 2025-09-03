using LinkDev.Talabat.Domain.Common;
using LinkDev.Talabat.Domain.Contracts;
using LinkDev.Talabat.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace LinkDev.Talabat.Infrastructure.Persistence.Repositories;

public class GenericRepository<TEntity, TKey>(StoreContext storeContext)
    : IGenericRepository<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
    where TKey : IEquatable<TKey>
{
    public async Task<IEnumerable<TEntity>> GetAllAsync(bool withTracking = false)
        => withTracking
            // If true
            ? await storeContext.Set<TEntity>().AsTracking().ToListAsync()
            // If false
            : await storeContext.Set<TEntity>().AsNoTracking().ToListAsync();

    public async Task<TEntity?> GetAsync(TKey? id)
        => await storeContext.Set<TEntity>().FindAsync(id);

    public async Task AddAsync(TEntity entity)
        => await storeContext.Set<TEntity>().AddAsync(entity);

    public void Update(TEntity entity)
        => storeContext.Set<TEntity>().Update(entity);

    public void Delete(TEntity entity)
        => storeContext.Set<TEntity>().Remove(entity);
}