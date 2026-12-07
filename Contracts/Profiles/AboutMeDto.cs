namespace SinaHM.Contracts.Profiles;

public sealed record AboutMeDto
{
    public required string AboutMe { get; init; }
    public required string Location { get; init; }
    public required IReadOnlyList<string> Hobbies { get; init; }
    public string? PhotoUrl { get; init; }
    public string? ResumeUrl { get; init; }
}
