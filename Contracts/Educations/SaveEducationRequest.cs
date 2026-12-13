using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Educations;

public record SaveEducationRequest : SortableRequest
{
    /// <summary>Year, e.g. 2019.</summary>
    public int StartDate { get; init; }
    /// <summary>Year, or null if still studying.</summary>
    public int? EndDate { get; init; }
    public string? Grade { get; init; }
    public string? InstituteLogoUrl { get; init; }
    public IReadOnlyList<EducationTranslationRequest> Translations { get; init; } = [];
}

/// <summary>What GET /api/admin/educations returns: every <see cref="SaveEducationRequest"/> field as stored, plus the id.</summary>
public sealed record EducationAdminDto : SaveEducationRequest
{
    public required int Id { get; init; }
}

public sealed record EducationTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string InstituteName { get; init; } = string.Empty;
    public string DegreeName { get; init; } = string.Empty;
    public string FieldOfStudy { get; init; } = string.Empty;
    public string? Description { get; init; }
}
