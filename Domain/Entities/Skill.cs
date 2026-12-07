using SinaHM.Domain.Common;
using SinaHM.Domain.Enums;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class Skill : SortableEntity, ITranslatable<SkillTranslation>
{
    public int? ParentId { get; set; }

    public Skill? Parent { get; set; }

    public List<Skill> Children { get; set; } = new();

    public SkillLevel? Level { get; set; }

    public string? IconUrl { get; set; }

    public List<SkillTranslation> Translations { get; set; } = new();
}
