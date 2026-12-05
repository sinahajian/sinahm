using sinahm.Contracts.Common;

namespace sinahm.Contracts.WorkExperiences;

public sealed record WorkExperienceDto
{
    public required int Id { get; init; }
    public required string CompanyName { get; init; }
    public required string JobTitle { get; init; }
    public required string Location { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<string> Responsibilities { get; init; }
    public required IReadOnlyList<string> Achievements { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public bool IsCurrent { get; init; }
    public string? CompanyLogoUrl { get; init; }
    public string? CompanyWebsite { get; init; }
    public required IReadOnlyList<SkillSummaryDto> Skills { get; init; }
}
