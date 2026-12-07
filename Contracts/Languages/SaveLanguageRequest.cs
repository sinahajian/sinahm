using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Languages;

public sealed record SaveLanguageRequest : SortableRequest
{
    public string Name { get; init; } = string.Empty;
    /// <summary>A1, A2, B1, B2, C1, C2, Native.</summary>
    public string Level { get; init; } = string.Empty;
    public string? Certificate { get; init; }
}
