using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Interfaces.Repositories;

public interface ISkillRepository : ITranslatableRepository<Skill>
{
    /// <summary>Visible root skills with their Children filled in (whole tree).</summary>
    Task<IReadOnlyList<Skill>> GetTreeAsync(string langCode, CancellationToken cancellationToken = default);

    /// <summary>Tracked skills – use when attaching skills to a Project / WorkExperience.</summary>
    Task<IReadOnlyList<Skill>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

    Task<bool> HasChildrenAsync(int id, CancellationToken cancellationToken = default);
}
