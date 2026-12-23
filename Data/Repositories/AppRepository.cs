using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Interfaces.Repositories;
namespace SinaHM.Data.Repositories;
public class AppRepository(SinaHMDbContext context) : Repository<App>(context), IAppRepository
{
    public Task<List<App>> FindByIdentifierAsync(string identifier, CancellationToken ct = default)
        => DbSet.AsNoTracking().Where(x => x.AppIdentifier == identifier).Take(2).ToListAsync(ct);
    public Task<List<App>> ListAsync(CancellationToken ct = default)
        => DbSet.AsNoTracking().OrderBy(x => x.Name).ThenBy(x => x.Platform).ToListAsync(ct);
    public Task<App?> FindAsync(string identifier, AppPlatform platform, CancellationToken ct = default)
        => DbSet.FirstOrDefaultAsync(x => x.AppIdentifier == identifier && x.Platform == platform, ct);
}
