using SinaHM.Domain.Common;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class Education : SortableEntity, ITranslatable<EducationTranslation>
{
    public int StartDate { get; set; }

    public int? EndDate { get; set; }

    public string? Grade { get; set; }

    public string? InstituteLogoUrl { get; set; }

    public List<EducationTranslation> Translations { get; set; } = new();
}
