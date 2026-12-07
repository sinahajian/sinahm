using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Skills;

public sealed record SaveSkillRequest : SortableRequest
{
    public int? ParentId { get; init; }
    /// <summary>Beginner, Elementary, Intermediate, Advanced, Expert – or null.</summary>
    public string? Level { get; init; }
    public string? IconUrl { get; init; }
    public IReadOnlyList<SkillTranslationRequest> Translations { get; init; } = [];
}

public sealed record SkillTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
