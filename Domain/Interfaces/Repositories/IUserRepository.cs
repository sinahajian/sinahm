using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    /// <summary>Case-insensitive lookup. Returns a tracked user (so you can update the password hash).</summary>
    Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);

    Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>All users ordered by user name (read-only).</summary>
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
}
