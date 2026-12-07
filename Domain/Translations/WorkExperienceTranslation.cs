using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class WorkExperienceTranslation : TranslationEntity
{
    public int WorkExperienceId { get; set; }

    public WorkExperience WorkExperience { get; set; } = null!;

    public string JobTitle { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public List<string> Responsibilities { get; set; } = new();

    public List<string> Achievements { get; set; } = new();
}
