using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Model.TranslationsModel;

public class CertificationTranslation : BaseTranslationEntity
{
    public int CertificationId { get; set; }

    public Certification Certification { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
