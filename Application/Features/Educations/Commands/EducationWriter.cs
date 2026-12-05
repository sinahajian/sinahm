using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Educations;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Educations.Commands;

internal sealed class EducationWriter(TranslationService translations) : IEntityWriter<Education, SaveEducationRequest>
{
    private const int MinYear = 1900;
    private const int MaxYear = 2100;

    public async Task ApplyAsync(Education entity, SaveEducationRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        if (request.StartDate is < MinYear or > MaxYear)
            v.Add(nameof(request.StartDate), $"Must be a year between {MinYear} and {MaxYear}.");
        if (request.EndDate is < MinYear or > MaxYear)
            v.Add(nameof(request.EndDate), $"Must be a year between {MinYear} and {MaxYear}.");
        v.DateRange<int>(request.StartDate, request.EndDate, nameof(request.EndDate));
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) =>
        {
            v.Required(t.InstituteName, $"{field}.InstituteName");
            v.Required(t.DegreeName, $"{field}.DegreeName");
        });
        v.ThrowIfInvalid();

        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.Grade = request.Grade.NullIfEmpty();
        entity.InstituteLogoUrl = request.InstituteLogoUrl.NullIfEmpty();
        entity.ApplyOrdering(request);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.InstituteName = r.InstituteName.Clean();
            t.DegreeName = r.DegreeName.Clean();
            t.FieldOfStudy = r.FieldOfStudy.Clean();
            t.Description = r.Description.NullIfEmpty();
        });
    }
}
