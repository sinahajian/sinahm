using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.Enums;

namespace sinahm.Domain.Interfaces.Repositories;

public interface IResearchRepository : ITranslatableRepository<Research>
{
    Task<IReadOnlyList<Research>> GetByStatusAsync(ResearchStatus status, string langCode, CancellationToken cancellationToken = default);
}
