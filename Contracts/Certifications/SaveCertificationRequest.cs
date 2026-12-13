using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Certifications;

public record SaveCertificationRequest : SortableRequest
{
    public string Institute { get; init; } = string.Empty;
    public string? Level { get; init; }
    public DateOnly? IssueDate { get; init; }
    public DateOnly? ExpirationDate { get; init; }
    public string? CredentialId { get; init; }
    public string? CredentialUrl { get; init; }
    public string? ImageUrl { get; init; }
    public IReadOnlyList<CertificationTranslationRequest> Translations { get; init; } = [];
}

/// <summary>What GET /api/admin/certifications returns: every <see cref="SaveCertificationRequest"/> field as stored, plus the id.</summary>
public sealed record CertificationAdminDto : SaveCertificationRequest
{
    public required int Id { get; init; }
}

public sealed record CertificationTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
}
