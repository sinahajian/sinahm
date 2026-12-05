using sinahm.Contracts.Common;
using sinahm.Contracts.Skills;
using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Mappings;

internal static class SkillMappings
{
    public static SkillDto ToSkillDto(this Skill skill, string langCode)
    {
        var t = skill.GetTranslation(langCode);
        return new SkillDto
        {
            Id = skill.Id,
            Name = t?.Name ?? string.Empty,
            Description = t?.Description ?? string.Empty,
            Level = skill.Level?.ToString(),
            IconUrl = skill.IconUrl,
            Children = skill.Children
                .OrderBy(c => c.DisplayOrder)
                .Select(c => c.ToSkillDto(langCode))
                .ToList(),
        };
    }

    public static SkillSummaryDto ToSkillSummaryDto(this Skill skill, string langCode) => new()
    {
        Id = skill.Id,
        Name = skill.GetTranslation(langCode)?.Name ?? string.Empty,
        IconUrl = skill.IconUrl,
        Level = skill.Level?.ToString(),
    };

    public static IReadOnlyList<SkillSummaryDto> ToSkillSummaryDtos(this IEnumerable<Skill> skills, string langCode)
        => skills
            .OrderBy(s => s.DisplayOrder)
            .Select(s => s.ToSkillSummaryDto(langCode))
            .ToList();
}
