using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.WorkExperiences;

public sealed record SaveWorkExperienceRequest : SortableRequest
{
    public string CompanyName { get; init; } = string.Empty;
    public DateOnly StartDate { get; init; }
    /// <summary>Null = current job.</summary>
    public DateOnly? EndDate { get; init; }
    public string? CompanyLogoUrl { get; init; }
    public string? CompanyWebsite { get; init; }
    public IReadOnlyList<int> SkillIds { get; init; } = [];
    public IReadOnlyList<WorkExperienceTranslationRequest> Translations { get; init; } = [];
}

public sealed record WorkExperienceTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public IReadOnlyList<string> Responsibilities { get; init; } = [];
    public IReadOnlyList<string> Achievements { get; init; } = [];
}
