namespace sinahm.Contracts.SupportedLanguages;

/// <summary>A UI language the site can be shown in (for the language switcher).</summary>
public sealed record SupportedLanguageDto
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string NativeName { get; init; }
    public bool IsDefault { get; init; }
    public bool IsRtl { get; init; }
}
