using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Common;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Data.Repositories;

/// <summary>Base repository: get by id, add, remove. Saving is done by the UnitOfWork.</summary>
public class Repository<TEntity>(SinaHMDbContext context) : IRepository<TEntity> where TEntity : BaseEntity
{
    protected SinaHMDbContext Context { get; } = context;
    protected DbSet<TEntity> DbSet { get; } = context.Set<TEntity>();

    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        => await DbSet.AddAsync(entity, cancellationToken);

    public virtual void Remove(TEntity entity)
        => DbSet.Remove(entity);
}
