namespace sinahm.Contracts.Projects;

/// <summary>Project list / card item.</summary>
public sealed record ProjectNameDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string ShortDescription { get; init; }
    public string? CoverImageUrl { get; init; }
    public required string Type { get; init; }
    public required string Status { get; init; }
    public bool IsFeatured { get; init; }
}
