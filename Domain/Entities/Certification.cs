using SinaHM.Domain.Common;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class Certification : SortableEntity, ITranslatable<CertificationTranslation>
{
    public string Institute { get; set; } = string.Empty;

    public string? Level { get; set; }

    public DateOnly? IssueDate { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public string? CredentialId { get; set; }

    public string? CredentialUrl { get; set; }

    public string? ImageUrl { get; set; }

    public List<CertificationTranslation> Translations { get; set; } = new();
}
