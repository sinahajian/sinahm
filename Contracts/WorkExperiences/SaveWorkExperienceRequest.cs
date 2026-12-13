using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.WorkExperiences;

public record SaveWorkExperienceRequest : SortableRequest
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

/// <summary>What GET /api/admin/work-experiences returns: every <see cref="SaveWorkExperienceRequest"/> field as stored, plus the id.</summary>
public sealed record WorkExperienceAdminDto : SaveWorkExperienceRequest
{
    public required int Id { get; init; }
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
