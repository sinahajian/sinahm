using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Contacts;

public record SaveContactRequest : SortableRequest
{
    /// <summary>Email, Phone, LinkedIn, GitHub, Instagram, Website, Other.</summary>
    public string Type { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string? Url { get; init; }
}

/// <summary>What GET /api/admin/contacts returns: every <see cref="SaveContactRequest"/> field as stored, plus the id.</summary>
public sealed record ContactAdminDto : SaveContactRequest
{
    public required int Id { get; init; }
}
