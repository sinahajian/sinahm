using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Common;

namespace sinahm.Data.Repositories;

public class OrderRepository<TEntity> : Repository<TEntity>, IOrderRepository<TEntity> where TEntity : OrderBaseEntity
{
    public OrderRepository(SinahmDbContext context) : base(context)
    {
    }

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(bool includeHidden = false, CancellationToken cancellationToken = default)
        => await Ordered(DbSet.AsNoTracking(), includeHidden).ToListAsync(cancellationToken);

    /// <summary>Applies the visibility filter and DisplayOrder sorting.</summary>
    protected static IQueryable<TEntity> Ordered(IQueryable<TEntity> query, bool includeHidden = false)
        => (includeHidden ? query : query.Where(e => e.IsVisible))
            .OrderBy(e => e.DisplayOrder)
            .ThenBy(e => e.Id);


}
