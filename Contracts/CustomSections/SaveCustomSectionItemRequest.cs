using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.CustomSections;

public sealed record SaveCustomSectionItemRequest : SortableRequest
{
    public int CustomSectionId { get; init; }
    public string? ImageUrl { get; init; }
    public string? Link { get; init; }
    public IReadOnlyList<CustomSectionItemTranslationRequest> Translations { get; init; } = [];
}

public sealed record CustomSectionItemTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
