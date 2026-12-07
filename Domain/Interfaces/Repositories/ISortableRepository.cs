using SinaHM.Domain.Common;

namespace SinaHM.Domain.Interfaces.Repositories;

public interface ISortableRepository<TEntity> : IRepository<TEntity> where TEntity : SortableEntity
{
    /// <summary>All entities ordered by DisplayOrder. Hidden ones only when <paramref name="includeHidden"/> is true.</summary>
    Task<IReadOnlyList<TEntity>> GetAllAsync(bool includeHidden = false, CancellationToken cancellationToken = default);
}
