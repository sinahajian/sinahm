using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Interfaces.Repositories;

public interface IWorkExperienceRepository : ITranslatableRepository<WorkExperience>
{
    /// <summary>Jobs without an end date.</summary>
    Task<IReadOnlyList<WorkExperience>> GetCurrentAsync(string langCode, CancellationToken cancellationToken = default);
}
