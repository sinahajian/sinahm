using sinahm.Domain.Model.Common;

namespace sinahm.Domain.Model.Entities;

public class SupportedLanguage : OrderBaseEntity
{
    private string _NormalizedCode = string.Empty;
    public string NormalizedCode

    {

        get => _NormalizedCode;

        set => _NormalizedCode = value.Trim().ToLowerInvariant();

    }

    public string Name { get; set; } = string.Empty;

    public string NativeName { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public bool IsEnabled { get; set; } = true;

    public bool IsRtl { get; set; }
}