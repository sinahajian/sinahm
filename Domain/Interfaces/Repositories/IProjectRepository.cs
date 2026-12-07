using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Interfaces.Repositories;

public interface IProjectRepository : ITranslatableRepository<Project>
{
    /// <summary>Visible projects with IsFeatured = true.</summary>
    Task<IReadOnlyList<Project>> GetFeaturedAsync(string langCode, CancellationToken cancellationToken = default);
}
