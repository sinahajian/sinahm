namespace SinaHM.Contracts.FavoriteBooks;

public sealed record FavoriteBookDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Notes { get; init; }
    public required string CoverImageUrl { get; init; }
    public string? Author { get; init; }
}
