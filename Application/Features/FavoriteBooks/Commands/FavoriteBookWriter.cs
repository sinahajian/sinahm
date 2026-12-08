using SinaHM.Application.Common.Validation;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.FavoriteBooks;
using SinaHM.Domain.Entities;

namespace SinaHM.Application.Features.FavoriteBooks.Commands;

internal sealed class FavoriteBookWriter(TranslationService translations) : IEntityWriter<FavoriteBook, SaveFavoriteBookRequest>
{
    public async Task ApplyAsync(FavoriteBook entity, SaveFavoriteBookRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        v.Required(request.CoverImageUrl, nameof(request.CoverImageUrl));
        v.WebUrl(request.CoverImageUrl, nameof(request.CoverImageUrl), allowLocal: true);
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.Title, $"{field}.Title"));
        v.ThrowIfInvalid();
        entity.CoverImageUrl = request.CoverImageUrl.Clean();
        entity.Author = request.Author.NullIfEmpty();
        entity.ApplyOrdering(request);
        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.Title = r.Title.Clean();
            t.Notes = r.Notes.Clean();
        });
    }
}
