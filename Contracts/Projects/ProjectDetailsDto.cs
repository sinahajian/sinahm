using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Projects;

public sealed record ProjectDetailsDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string ShortDescription { get; init; }
    public required string Description { get; init; }
    public required string Overview { get; init; }
    public string? MyResponsibilities { get; init; }
    public string? AndroidUrl { get; init; }
    public string? IosUrl { get; init; }
    public string? GitHubUrl { get; init; }
    public string? DemoUrl { get; init; }
    public string? WebsiteUrl { get; init; }
    public string? CoverImageUrl { get; init; }
    public required IReadOnlyList<string> Images { get; init; }
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public required string Status { get; init; }
    public required string Type { get; init; }
    public bool IsFeatured { get; init; }
    public required IReadOnlyList<SkillSummaryDto> TechnologySkills { get; init; }
    public required IReadOnlyList<SkillSummaryDto> ArchitectureSkills { get; init; }
}
