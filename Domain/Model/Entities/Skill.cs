using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Enums;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Domain.Model.Entities;

public class Skill : OrderBaseEntity, ITranslatable<SkillTranslation>
{
    public int? ParentId { get; set; }

    public Skill? Parent { get; set; }

    public List<Skill> Children { get; set; } = new();

    public SkillLevel? Level { get; set; }

    public string? IconUrl { get; set; }

    public List<SkillTranslation> Translations { get; set; } = new();
}
