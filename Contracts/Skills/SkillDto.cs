namespace SinaHM.Contracts.Skills;

/// <summary>Skill tree node (e.g. Backend → C#, EF Core).</summary>
public sealed record SkillDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public string? Level { get; init; }
    public string? IconUrl { get; init; }
    public required IReadOnlyList<SkillDto> Children { get; init; }
}
