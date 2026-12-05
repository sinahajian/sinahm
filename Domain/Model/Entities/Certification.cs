using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Domain.Model.Entities;

public class Certification : OrderBaseEntity, ITranslatable<CertificationTranslation>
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
