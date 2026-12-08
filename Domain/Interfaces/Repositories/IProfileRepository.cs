using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Interfaces.Repositories;

public interface IProfileRepository : ITranslatableRepository<Profile>
{
    /// <summary>The site owner's profile (first visible one).</summary>
    Task<Profile?> GetMainAsync(string langCode, CancellationToken cancellationToken = default);

    /// <summary>True when a profile already exists (visible or hidden). The site has exactly one owner.</summary>
    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
}
