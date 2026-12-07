using SinaHM.Domain.Common;

namespace SinaHM.Domain.Entities;

/// <summary>A language the website can be shown in (en, de, fa, ...).</summary>
public class SupportedLanguage : SortableEntity
{
    private string _code = string.Empty;

    /// <summary>e.g. "en". Always stored trimmed and lowercase.</summary>
    public string Code
    {
        get => _code;
        set => _code = NormalizeCode(value);
    }

    public string Name { get; set; } = string.Empty;

    public string NativeName { get; set; } = string.Empty;

    /// <summary>Exactly one language is the default. Its translations are the fallback for every visitor.</summary>
    public bool IsDefault { get; set; }

    /// <summary>False = not offered to visitors and its translations are not shown.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Right-to-left script, e.g. Persian.</summary>
    public bool IsRtl { get; set; }

    /// <summary>The one place that defines how a language code is compared: trimmed and lowercase.</summary>
    public static string NormalizeCode(string? code) => (code ?? string.Empty).Trim().ToLowerInvariant();
}
