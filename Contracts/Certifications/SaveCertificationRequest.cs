using sinahm.Contracts.Common;

namespace sinahm.Contracts.Certifications;

public sealed record SaveCertificationRequest : OrderedRequest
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

public sealed record CertificationTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
}
