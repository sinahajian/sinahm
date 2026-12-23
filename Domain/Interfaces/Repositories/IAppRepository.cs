using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;
namespace SinaHM.Domain.Interfaces.Repositories;
public interface IAppRepository : IRepository<App>
{
    Task<List<App>> FindByIdentifierAsync(string identifier, CancellationToken ct = default);
    Task<List<App>> ListAsync(CancellationToken ct = default);
    Task<App?> FindAsync(string identifier, AppPlatform platform, CancellationToken ct = default);
}
