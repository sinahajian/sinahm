namespace sinahm.Contracts.Common;

/// <summary>Small skill item used inside projects and work experiences.</summary>
public sealed record SkillSummaryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public string? IconUrl { get; init; }
    public string? Level { get; init; }
}
