using SinaHM.Domain.Common;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class WorkExperience : SortableEntity, ITranslatable<WorkExperienceTranslation>
{
    public string CompanyName { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? CompanyLogoUrl { get; set; }

    public string? CompanyWebsite { get; set; }

    public List<Skill> Skills { get; set; } = new();

    public bool IsCurrent => EndDate == null;

    public List<WorkExperienceTranslation> Translations { get; set; } = new();
}
