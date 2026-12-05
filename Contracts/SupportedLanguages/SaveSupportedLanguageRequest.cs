using sinahm.Contracts.Common;

namespace sinahm.Contracts.SupportedLanguages;

public sealed record SaveSupportedLanguageRequest : OrderedRequest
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
