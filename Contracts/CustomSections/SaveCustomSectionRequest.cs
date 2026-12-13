using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.CustomSections;

public record SaveCustomSectionRequest : SortableRequest
{
    /// <summary>URL part, e.g. "my-gallery". Stored lowercase.</summary>
    public string Slug { get; init; } = string.Empty;
    public string? IconUrl { get; init; }
    public string? CoverImageUrl { get; init; }
    public IReadOnlyList<string> Images { get; init; } = [];
    public string? ExternalUrl { get; init; }
    public bool ShowInDock { get; init; }
    public IReadOnlyList<CustomSectionTranslationRequest> Translations { get; init; } = [];
}

/// <summary>What GET /api/admin/custom-sections returns: every <see cref="SaveCustomSectionRequest"/> field as stored, plus the id.</summary>
public sealed record CustomSectionAdminDto : SaveCustomSectionRequest
{
    public required int Id { get; init; }
}

public sealed record CustomSectionTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
