using sinahm.Contracts.Common;

namespace sinahm.Contracts.Contacts;

public sealed record SaveContactRequest : OrderedRequest
{
    /// <summary>Email, Phone, LinkedIn, GitHub, Instagram, Website, Other.</summary>
    public string Type { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string? Url { get; init; }
}
