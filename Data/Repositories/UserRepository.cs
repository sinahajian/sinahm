using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Data.Repositories;

public class UserRepository(SinaHMDbContext context) : Repository<User>(context), IUserRepository
{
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
