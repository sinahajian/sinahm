using sinahm.Contracts.Common;

namespace sinahm.Contracts.Skills;

public sealed record SaveSkillRequest : OrderedRequest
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
