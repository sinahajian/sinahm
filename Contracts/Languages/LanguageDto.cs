namespace sinahm.Contracts.Languages;

/// <summary>A language the profile owner speaks.</summary>
public sealed record LanguageDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Level { get; init; }
    public string? Certificate { get; init; }
}
