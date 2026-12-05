using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Model.TranslationsModel;

public class WorkExperienceTranslation : BaseTranslationEntity
{
    public int WorkExperienceId { get; set; }

    public WorkExperience WorkExperience { get; set; } = null!;

    public string JobTitle { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public List<string> Responsibilities { get; set; } = new();

    public List<string> Achievements { get; set; } = new();
}
