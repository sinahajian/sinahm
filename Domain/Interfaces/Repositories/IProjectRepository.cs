using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.Enums;

namespace sinahm.Domain.Interfaces.Repositories;

public interface IProjectRepository : ITranslatableRepository<Project>
{
    Task<IReadOnlyList<Project>> GetFeaturedAsync(string langCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Project>> GetByTypeAsync(ProjectType type, string langCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Project>> GetBySkillAsync(int skillId, string langCode, CancellationToken cancellationToken = default);
}
