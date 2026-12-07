using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Interfaces.Repositories;

public interface ICertificationRepository : ITranslatableRepository<Certification>
{
    /// <summary>Certifications that have no expiration date or do not expire before <paramref name="today"/>.</summary>
    Task<IReadOnlyList<Certification>> GetValidAsync(DateOnly today, string langCode, CancellationToken cancellationToken = default);
}
