namespace sinahm.Contracts.CustomSections;

/// <summary>Custom section list / dock item.</summary>
public sealed record CustomSectionDto
{
    public required int Id { get; init; }
    public required string Slug { get; init; }
    public required string Name { get; init; }
    public required string ShortDescription { get; init; }
    public string? IconUrl { get; init; }
    public string? CoverImageUrl { get; init; }
    public string? ExternalUrl { get; init; }
    public bool ShowInDock { get; init; }
}
