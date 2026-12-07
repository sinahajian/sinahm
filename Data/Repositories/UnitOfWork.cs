using SinaHM.Domain.Interfaces;

namespace SinaHM.Data.Repositories;

public class UnitOfWork(SinaHMDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        await operation(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        // Disposing an uncommitted transaction rolls it back, also on errors and cancellation.
    }
}
