using sinahm.Domain.Model.Common;

namespace sinahm.Domain.Interfaces.Repositories;

public interface IOrderRepository<TEntity> : IRepository<TEntity> where TEntity : OrderBaseEntity
{
    /// <summary>All entities ordered by DisplayOrder. Hidden ones only when <paramref name="includeHidden"/> is true.</summary>
    Task<IReadOnlyList<TEntity>> GetAllAsync(bool includeHidden = false, CancellationToken cancellationToken = default);
}
