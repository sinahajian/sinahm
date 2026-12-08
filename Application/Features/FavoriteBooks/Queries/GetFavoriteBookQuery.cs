using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.FavoriteBooks.Queries;

public sealed record GetFavoriteBookQuery(string LangCode) : IQuery<IReadOnlyList<FavoriteBookDto>>;

internal sealed class GetFavoriteBookQueryHandler(IFavoriteBookRepository books)
    : IQueryHandler<GetFavoriteBookQuery, IReadOnlyList<FavoriteBookDto>>
{
    public async Task<IReadOnlyList<FavoriteBookDto>> HandleAsync(GetFavoriteBookQuery query, CancellationToken cancellationToken = default)
    {
        var result = await books.GetAllLocalizedAsync(query.LangCode, cancellationToken: cancellationToken);
        return result.Select(r => r.ToFavoriteBookDto(query.LangCode)).ToList();
    }
}
