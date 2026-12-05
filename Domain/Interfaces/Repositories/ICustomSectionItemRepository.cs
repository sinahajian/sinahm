using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Interfaces.Repositories;

public interface ICustomSectionItemRepository : ITranslatableRepository<CustomSectionItem>
{
    Task<IReadOnlyList<CustomSectionItem>> GetBySectionIdAsync(int sectionId, string langCode, CancellationToken cancellationToken = default);
}
