using sinahm.Domain.Interfaces;

namespace sinahm.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SinahmDbContext _context;

    public UnitOfWork(SinahmDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
