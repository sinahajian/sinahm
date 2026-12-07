using SinaHM.Application.Common.Validation;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Common.Writing;

internal static class SkillReferences
{
    /// <summary>Loads tracked skills by id; adds a validation error for unknown ids.</summary>
    public static async Task<List<Skill>> LoadAsync(
        ISkillRepository skills, IReadOnlyList<int>? ids, string field,
        ValidationBuilder validation, CancellationToken cancellationToken)
    {
        if (ids is null || ids.Count == 0)
            return [];

        var found = await skills.GetByIdsAsync(ids, cancellationToken);
        var missing = ids.Distinct().Except(found.Select(s => s.Id)).ToList();
        if (missing.Count > 0)
            validation.Add(field, $"Unknown skill id(s): {string.Join(", ", missing)}.");

        return found.ToList();
    }
}
