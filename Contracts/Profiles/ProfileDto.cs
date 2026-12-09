namespace SinaHM.Contracts.Profiles;

public sealed record ProfileDto
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string FullName { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string AboutMe { get; init; }
    public required string Location { get; init; }
    public required IReadOnlyList<string> Hobbies { get; init; }
    public string? PhotoUrl { get; init; }
    public string? ResumeUrl { get; init; }
    public string? DisplayName { get; init; }
    public bool IsAvailable { get; init; }
}
