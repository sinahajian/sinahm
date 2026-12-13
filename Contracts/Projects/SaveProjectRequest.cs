using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Projects;

public record SaveProjectRequest : SortableRequest
{
    public IReadOnlyList<int> TechnologySkillIds { get; init; } = [];
    public IReadOnlyList<int> ArchitectureSkillIds { get; init; } = [];
    public string? AndroidUrl { get; init; }
    public string? IosUrl { get; init; }
    public string? GitHubUrl { get; init; }
    public string? DemoUrl { get; init; }
    public string? WebsiteUrl { get; init; }
    public string? CoverImageUrl { get; init; }
    public IReadOnlyList<string> Images { get; init; } = [];
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    /// <summary>Planned, InProgress, Completed, Archived.</summary>
    public string Status { get; init; } = string.Empty;
    /// <summary>Personal, Commercial, Academic, OpenSource, Freelance.</summary>
    public string Type { get; init; } = string.Empty;
    public bool IsFeatured { get; init; }
    public IReadOnlyList<ProjectTranslationRequest> Translations { get; init; } = [];
}

/// <summary>What GET /api/admin/projects returns: every <see cref="SaveProjectRequest"/> field as stored, plus the id.</summary>
public sealed record ProjectAdminDto : SaveProjectRequest
{
    public required int Id { get; init; }
}

public sealed record ProjectTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Overview { get; init; } = string.Empty;
    public string? MyResponsibilities { get; init; }
}
