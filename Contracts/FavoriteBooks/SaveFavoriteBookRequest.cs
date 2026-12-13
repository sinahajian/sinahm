using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.FavoriteBooks;

public record SaveFavoriteBookRequest : SortableRequest
{
    public string CoverImageUrl { get; init; } = string.Empty;
    public string? Author { get; init; }
    public IReadOnlyList<FavoriteBookTranslationRequest> Translations { get; init; } = [];
}

/// <summary>What GET /api/admin/favorite-books returns: every <see cref="SaveFavoriteBookRequest"/> field as stored, plus the id.</summary>
public sealed record FavoriteBookAdminDto : SaveFavoriteBookRequest
{
    public required int Id { get; init; }
}

public sealed record FavoriteBookTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Notes { get; init; } = string.Empty;
}
