namespace SinaHM.Contracts.Educations;

public sealed record EducationDto
{
    public required int Id { get; init; }
    public required string InstituteName { get; init; }
    public required string DegreeName { get; init; }
    public required string FieldOfStudy { get; init; }
    public string? Description { get; init; }
    /// <summary>Year, e.g. 2019.</summary>
    public int StartDate { get; init; }
    /// <summary>Year, or null if still studying.</summary>
    public int? EndDate { get; init; }
    public string? Grade { get; init; }
    public string? InstituteLogoUrl { get; init; }
}
