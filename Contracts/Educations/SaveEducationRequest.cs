using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Educations;

public sealed record SaveEducationRequest : SortableRequest
{
    /// <summary>Year, e.g. 2019.</summary>
    public int StartDate { get; init; }
    /// <summary>Year, or null if still studying.</summary>
    public int? EndDate { get; init; }
    public string? Grade { get; init; }
    public string? InstituteLogoUrl { get; init; }
    public IReadOnlyList<EducationTranslationRequest> Translations { get; init; } = [];
}

public sealed record EducationTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string InstituteName { get; init; } = string.Empty;
    public string DegreeName { get; init; } = string.Empty;
    public string FieldOfStudy { get; init; } = string.Empty;
    public string? Description { get; init; }
}
