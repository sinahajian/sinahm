using System.Text.RegularExpressions;
using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.CustomSections;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.CustomSections.Commands;

internal sealed partial class CustomSectionWriter(TranslationService translations, ICustomSectionRepository sections)
    : IEntityWriter<CustomSection, SaveCustomSectionRequest>
{
    public async Task ApplyAsync(CustomSection entity, SaveCustomSectionRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        var slug = CustomSection.NormalizeSlug(request.Slug ?? string.Empty);
        if (slug.Length == 0)
            v.Add(nameof(request.Slug), "This field is required.");
        else if (!SlugPattern().IsMatch(slug))
            v.Add(nameof(request.Slug), "Use only a-z, 0-9 and single dashes, e.g. \"my-gallery\".");
        else if (await sections.IsSlugTakenAsync(slug, entity.Id == 0 ? null : entity.Id, cancellationToken))
            v.Add(nameof(request.Slug), $"Slug '{slug}' is already used.");
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.Name, $"{field}.Name"));
        v.ThrowIfInvalid();

        entity.Slug = slug;
        entity.IconUrl = request.IconUrl.NullIfEmpty();
        entity.CoverImageUrl = request.CoverImageUrl.NullIfEmpty();
        entity.Images = request.Images.CleanList();
        entity.ExternalUrl = request.ExternalUrl.NullIfEmpty();
        entity.ShowInDock = request.ShowInDock;
        entity.ApplyOrdering(request);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.Name = r.Name.Clean();
            t.ShortDescription = r.ShortDescription.Clean();
            t.Description = r.Description.Clean();
        });
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();
}
