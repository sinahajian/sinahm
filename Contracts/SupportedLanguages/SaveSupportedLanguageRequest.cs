using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.SupportedLanguages;

public record SaveSupportedLanguageRequest : SortableRequest
{
    /// <summary>e.g. "en", "fa". Stored lowercase.</summary>
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string NativeName { get; init; } = string.Empty;
    /// <summary>Setting this to true moves the default from the old language to this one.</summary>
    public bool IsDefault { get; init; }
    public bool IsEnabled { get; init; } = true;
    public bool IsRtl { get; init; }
}

/// <summary>What GET /api/admin/supported-languages returns: every <see cref="SaveSupportedLanguageRequest"/> field as stored, plus the id.</summary>
public sealed record SupportedLanguageAdminDto : SaveSupportedLanguageRequest
{
    public required int Id { get; init; }
}
