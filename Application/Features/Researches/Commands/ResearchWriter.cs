using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Researches;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.Enums;

namespace sinahm.Application.Features.Researches.Commands;

internal sealed class ResearchWriter(TranslationService translations) : IEntityWriter<Research, SaveResearchRequest>
{
    public async Task ApplyAsync(Research entity, SaveResearchRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        var status = v.RequiredEnum<ResearchStatus>(request.Status, nameof(request.Status));
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.Title, $"{field}.Title"));
        v.ThrowIfInvalid();

        entity.Authors = request.Authors.CleanList();
        entity.Publisher = request.Publisher.NullIfEmpty();
        entity.ConferenceName = request.ConferenceName.NullIfEmpty();
        entity.DOI = request.Doi.NullIfEmpty();
        entity.PublicationUrl = request.PublicationUrl.NullIfEmpty();
        entity.GitHubUrl = request.GitHubUrl.NullIfEmpty();
        entity.PublicationDate = request.PublicationDate;
        entity.Status = status;
        entity.ApplyOrdering(request);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.Title = r.Title.Clean();
            t.Abstract = r.Abstract.Clean();
            t.Keywords = r.Keywords.CleanList();
        });
    }
}
