using SinaHM.Domain.Common;

namespace SinaHM.Domain.Interfaces.Repositories;

/// <summary>
/// Basic operations for every entity. Entities returned by GetByIdAsync are tracked:
/// change their properties and call IUnitOfWork.SaveChangesAsync – no Update call needed.
/// </summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Remove(TEntity entity);
}
