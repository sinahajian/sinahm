namespace SinaHM.Contracts.Certifications;

public sealed record CertificationDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string Institute { get; init; }
    public string? Level { get; init; }
    public DateOnly? IssueDate { get; init; }
    public DateOnly? ExpirationDate { get; init; }
    public bool IsExpired { get; init; }
    public string? CredentialId { get; init; }
    public string? CredentialUrl { get; init; }
    public string? ImageUrl { get; init; }
}
