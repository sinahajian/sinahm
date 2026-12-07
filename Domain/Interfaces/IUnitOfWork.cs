namespace SinaHM.Domain.Interfaces;

/// <summary>
/// Saves all changes made through the repositories in one go.
/// Repositories never save by themselves; handlers call SaveChangesAsync at the end.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>Commits all saves in the operation together; rolls them back on failure.</summary>
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default);
}
