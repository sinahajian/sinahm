using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        var normalized = User.NormalizeUserName(userName);
        return await DbSet.FirstOrDefaultAsync(u => u.UserName == normalized, cancellationToken);
    }

    public async Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default)
    {
        var normalized = User.NormalizeUserName(userName);
        return await DbSet.AnyAsync(u => u.UserName == normalized, cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        => await DbSet.CountAsync(cancellationToken);
}
