using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.Profiles;

public record SaveProfileRequest : SortableRequest
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? DisplayName { get; init; }
    public bool IsAvailable { get; init; }
    public string? PhotoUrl { get; init; }
    public IReadOnlyList<ProfileTranslationRequest> Translations { get; init; } = [];
}

/// <summary>What GET /api/admin/profiles returns: every <see cref="SaveProfileRequest"/> field as stored, plus the id.</summary>
public sealed record ProfileAdminDto : SaveProfileRequest
{
    public required int Id { get; init; }
}

public sealed record ProfileTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string AboutMe { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public IReadOnlyList<string> Hobbies { get; init; } = [];
    public string? ResumeUrl { get; init; }
}
