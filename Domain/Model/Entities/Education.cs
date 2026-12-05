using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Domain.Model.Entities;

public class Education : OrderBaseEntity, ITranslatable<EducationTranslation>
{
    public int StartDate { get; set; }

    public int? EndDate { get; set; }

    public string? Grade { get; set; }

    public string? InstituteLogoUrl { get; set; }

    public List<EducationTranslation> Translations { get; set; } = new();
}
