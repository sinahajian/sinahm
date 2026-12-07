using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Researches;

public sealed record SaveResearchRequest : SortableRequest
{
    public IReadOnlyList<string> Authors { get; init; } = [];
    public string? Publisher { get; init; }
    public string? ConferenceName { get; init; }
    public string? Doi { get; init; }
    public string? PublicationUrl { get; init; }
    public string? GitHubUrl { get; init; }
    public DateOnly? PublicationDate { get; init; }
    /// <summary>InProgress, Submitted, UnderReview, Accepted, Published.</summary>
    public string Status { get; init; } = string.Empty;
    public IReadOnlyList<ResearchTranslationRequest> Translations { get; init; } = [];
}

public sealed record ResearchTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Abstract { get; init; } = string.Empty;
    public IReadOnlyList<string> Keywords { get; init; } = [];
}
