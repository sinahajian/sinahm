using SinaHM.Application.Common.Validation;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Profiles;
using SinaHM.Domain.Entities;

namespace SinaHM.Application.Features.Profiles.Commands;

internal sealed class ProfileWriter(TranslationService translations) : IEntityWriter<Profile, SaveProfileRequest>
{
    public async Task ApplyAsync(Profile entity, SaveProfileRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        v.Required(request.FirstName, nameof(request.FirstName));
        v.Required(request.LastName, nameof(request.LastName));
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.Title, $"{field}.Title"));
        v.ThrowIfInvalid();

        entity.FirstName = request.FirstName.Clean();
        entity.LastName = request.LastName.Clean();
        entity.DisplayName = request.DisplayName.NullIfEmpty();
        entity.IsAvailable = request.IsAvailable;
        entity.PhotoUrl = request.PhotoUrl.NullIfEmpty();
        entity.ApplyOrdering(request);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.Title = r.Title.Clean();
            t.Description = r.Description.Clean();
            t.AboutMe = r.AboutMe.Clean();
            t.Location = r.Location.Clean();
            t.Hobbies = r.Hobbies.CleanList();
            t.ResumeUrl = r.ResumeUrl.NullIfEmpty();
        });
    }
}
