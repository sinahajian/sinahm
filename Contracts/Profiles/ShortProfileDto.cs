namespace SinaHM.Contracts.Profiles;

/// <summary>Header / hero card.</summary>
public sealed record ShortProfileDto
{
    public required string FullName { get; init; }
    public required string Title { get; init; }
    public required string Location { get; init; }
    public string? PhotoUrl { get; init; }
    public string? DisplayName { get; init; }
    public bool IsAvailable { get; init; }
}
