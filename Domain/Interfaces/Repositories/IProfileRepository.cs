using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Interfaces.Repositories;

public interface IProfileRepository : ITranslatableRepository<Profile>
{
    /// <summary>The site owner's profile (first visible one).</summary>
    Task<Profile?> GetMainAsync(string langCode, CancellationToken cancellationToken = default);
}
