using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class EducationTranslation : TranslationEntity
{
    public int EducationId { get; set; }

    public Education Education { get; set; } = null!;

    public string InstituteName { get; set; } = string.Empty;

    public string DegreeName { get; set; } = string.Empty;

    public string FieldOfStudy { get; set; } = string.Empty;

    public string? Description { get; set; }
}
