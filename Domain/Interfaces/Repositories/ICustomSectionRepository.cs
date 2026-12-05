using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Interfaces.Repositories;

public interface ICustomSectionRepository : ITranslatableRepository<CustomSection>
{
    /// <summary>Section with its visible Items (and their translations).</summary>
    Task<CustomSection?> GetBySlugAsync(string slug, string langCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CustomSection>> GetDockSectionsAsync(string langCode, CancellationToken cancellationToken = default);

    Task<bool> IsSlugTakenAsync(string slug, int? excludeId = null, CancellationToken cancellationToken = default);
}
