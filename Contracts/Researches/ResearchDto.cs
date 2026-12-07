namespace SinaHM.Contracts.Researches;

public sealed record ResearchDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Abstract { get; init; }
    public required IReadOnlyList<string> Keywords { get; init; }
    public required IReadOnlyList<string> Authors { get; init; }
    public string? Publisher { get; init; }
    public string? ConferenceName { get; init; }
    public string? Doi { get; init; }
    public string? PublicationUrl { get; init; }
    public string? GitHubUrl { get; init; }
    public DateOnly? PublicationDate { get; init; }
    public required string Status { get; init; }
}
