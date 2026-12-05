using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.CustomSections;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.CustomSections.Commands;

internal sealed class CustomSectionItemWriter(TranslationService translations, ICustomSectionRepository sections)
    : IEntityWriter<CustomSectionItem, SaveCustomSectionItemRequest>
{
    public async Task ApplyAsync(CustomSectionItem entity, SaveCustomSectionItemRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        if (await sections.GetByIdAsync(request.CustomSectionId, cancellationToken) is null)
            v.Add(nameof(request.CustomSectionId), $"Custom section {request.CustomSectionId} does not exist.");
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.Title, $"{field}.Title"));
        v.ThrowIfInvalid();

        entity.CustomSectionId = request.CustomSectionId;
        entity.ImageUrl = request.ImageUrl.NullIfEmpty();
        entity.Link = request.Link.NullIfEmpty();
        entity.ApplyOrdering(request);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.Title = r.Title.Clean();
            t.Description = r.Description.Clean();
        });
    }
}
