using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Common;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Data.Repositories;

/// <summary>Adds "get all, sorted by DisplayOrder, without hidden ones".</summary>
public class SortableRepository<TEntity>(SinaHMDbContext context)
    : Repository<TEntity>(context), ISortableRepository<TEntity>
    where TEntity : SortableEntity
{
    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(bool includeHidden = false, CancellationToken cancellationToken = default)
        => await Ordered(DbSet.AsNoTracking(), includeHidden).ToListAsync(cancellationToken);

    /// <summary>Removes hidden entities (unless <paramref name="includeHidden"/>) and sorts by DisplayOrder.</summary>
    protected static IQueryable<TEntity> Ordered(IQueryable<TEntity> query, bool includeHidden = false)
        => (includeHidden ? query : query.Where(e => e.IsVisible))
            .OrderBy(e => e.DisplayOrder)
            .ThenBy(e => e.Id);
}
