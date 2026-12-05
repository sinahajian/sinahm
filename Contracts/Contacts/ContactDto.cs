namespace sinahm.Contracts.Contacts;

public sealed record ContactDto
{
    public required int Id { get; init; }
    /// <summary>Email, Phone, LinkedIn, GitHub, Instagram, Website, Other.</summary>
    public required string Type { get; init; }
    public required string Value { get; init; }
    public string? Url { get; init; }
}
