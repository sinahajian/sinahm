using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Model.TranslationsModel;

public class EducationTranslation : BaseTranslationEntity
{
    public int EducationId { get; set; }

    public Education Education { get; set; } = null!;

    public string InstituteName { get; set; } = string.Empty;

    public string DegreeName { get; set; } = string.Empty;

    public string FieldOfStudy { get; set; } = string.Empty;

    public string? Description { get; set; }
}
