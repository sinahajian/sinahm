using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Application.Mappings;

internal static class FavoriteBookMappings
{
    public static FavoriteBookDto ToFavoriteBookDto(this FavoriteBook book, string langCode)
    {
        var t = book.GetTranslation(langCode);
        return new FavoriteBookDto
        {
            Id = book.Id, Title = t?.Title ?? string.Empty, Notes = t?.Notes ?? string.Empty,
            CoverImageUrl = book.CoverImageUrl, Author = book.Author,
        };
    }
}
