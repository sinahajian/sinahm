using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class SkillTranslation : TranslationEntity
{
    public int SkillId { get; set; }

    public Skill Skill { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
