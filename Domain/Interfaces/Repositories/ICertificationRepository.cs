using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Interfaces.Repositories;

public interface ICertificationRepository : ITranslatableRepository<Certification>
{
    /// <summary>Certifications that have no expiration date or are not expired yet.</summary>
    Task<IReadOnlyList<Certification>> GetValidAsync(string langCode, CancellationToken cancellationToken = default);
}
