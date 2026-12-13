using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.CustomSections;

public record SaveCustomSectionItemRequest : SortableRequest
{
    public int CustomSectionId { get; init; }
    public string? ImageUrl { get; init; }
    public string? Link { get; init; }
    public IReadOnlyList<CustomSectionItemTranslationRequest> Translations { get; init; } = [];
}

/// <summary>What GET /api/admin/custom-section-items returns: every <see cref="SaveCustomSectionItemRequest"/> field as stored, plus the id.</summary>
public sealed record CustomSectionItemAdminDto : SaveCustomSectionItemRequest
{
    public required int Id { get; init; }
}

public sealed record CustomSectionItemTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
