using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Contacts;

public sealed record SaveContactRequest : SortableRequest
{
    /// <summary>Email, Phone, LinkedIn, GitHub, Instagram, Website, Other.</summary>
    public string Type { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string? Url { get; init; }
}
