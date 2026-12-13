using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.FavoriteBooks.Queries;

/// <summary>Admin: every favorite book, hidden ones too, with all translations.</summary>
public sealed record GetAdminFavoriteBooksQuery : IQuery<IReadOnlyList<FavoriteBookAdminDto>>;

/// <summary>Admin: one favorite book, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminFavoriteBookByIdQuery(int Id) : IQuery<FavoriteBookAdminDto>;

internal sealed class AdminFavoriteBookQueryHandler(IFavoriteBookRepository favoriteBooks)
    : IQueryHandler<GetAdminFavoriteBooksQuery, IReadOnlyList<FavoriteBookAdminDto>>,
      IQueryHandler<GetAdminFavoriteBookByIdQuery, FavoriteBookAdminDto>
{
    public async Task<IReadOnlyList<FavoriteBookAdminDto>> HandleAsync(GetAdminFavoriteBooksQuery query, CancellationToken cancellationToken = default)
    {
        var result = await favoriteBooks.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(b => b.ToAdminDto()).ToList();
    }

    public async Task<FavoriteBookAdminDto> HandleAsync(GetAdminFavoriteBookByIdQuery query, CancellationToken cancellationToken = default)
    {
        var favoriteBook = await favoriteBooks.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(FavoriteBook), query.Id);
        return favoriteBook.ToAdminDto();
    }
}
