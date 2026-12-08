using SinaHM.Contracts.Common;

namespace SinaHM.Contracts.FavoriteBooks;

public sealed record SaveFavoriteBookRequest : SortableRequest
{
    public string CoverImageUrl { get; init; } = string.Empty;
    public string? Author { get; init; }
    public IReadOnlyList<FavoriteBookTranslationRequest> Translations { get; init; } = [];
}

public sealed record FavoriteBookTranslationRequest : ITranslationRequest
{
    public string LangCode { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Notes { get; init; } = string.Empty;
}
