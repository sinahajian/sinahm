using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Domain.Model.Entities;

public class WorkExperience : OrderBaseEntity, ITranslatable<WorkExperienceTranslation>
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
