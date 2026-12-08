using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Projects;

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
    public string? AndroidUrl { get; init; }
    public string? IosUrl { get; init; }
    public string? WebsiteUrl { get; init; }
    public string? GitHubUrl { get; init; }
    public string? DemoUrl { get; init; }
    public required IReadOnlyList<SkillSummaryDto> TechnologySkills { get; init; }
    public required IReadOnlyList<SkillSummaryDto> ArchitectureSkills { get; init; }
}
