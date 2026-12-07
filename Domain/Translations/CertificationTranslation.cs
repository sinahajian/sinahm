using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class CertificationTranslation : TranslationEntity
{
    public int CertificationId { get; set; }

    public Certification Certification { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
