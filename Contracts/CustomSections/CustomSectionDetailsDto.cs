namespace sinahm.Contracts.CustomSections;

public sealed record CustomSectionDetailsDto
{
    public required int Id { get; init; }
    public required string Slug { get; init; }
    public required string Name { get; init; }
    public required string ShortDescription { get; init; }
    public required string Description { get; init; }
    public string? IconUrl { get; init; }
    public string? CoverImageUrl { get; init; }
    public required IReadOnlyList<string> Images { get; init; }
    public string? ExternalUrl { get; init; }
    public required IReadOnlyList<CustomSectionItemDto> Items { get; init; }
}

public sealed record CustomSectionItemDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public string? ImageUrl { get; init; }
    public string? Link { get; init; }
}
