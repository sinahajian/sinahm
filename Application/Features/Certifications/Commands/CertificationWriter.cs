using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Certifications;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Certifications.Commands;

internal sealed class CertificationWriter(TranslationService translations) : IEntityWriter<Certification, SaveCertificationRequest>
{
    public async Task ApplyAsync(Certification entity, SaveCertificationRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        v.Required(request.Institute, nameof(request.Institute));
        v.DateRange(request.IssueDate, request.ExpirationDate, nameof(request.ExpirationDate));
        var languageIds = await translations.ResolveAsync(request.Translations, v, cancellationToken);
        v.ForEach(request.Translations, "Translations", (t, field) => v.Required(t.Name, $"{field}.Name"));
        v.ThrowIfInvalid();

        entity.Institute = request.Institute.Clean();
        entity.Level = request.Level.NullIfEmpty();
        entity.IssueDate = request.IssueDate;
        entity.ExpirationDate = request.ExpirationDate;
        entity.CredentialId = request.CredentialId.NullIfEmpty();
        entity.CredentialUrl = request.CredentialUrl.NullIfEmpty();
        entity.ImageUrl = request.ImageUrl.NullIfEmpty();
        entity.ApplyOrdering(request);

        TranslationService.Sync(entity.Translations, request.Translations, languageIds, (t, r) =>
        {
            t.Name = r.Name.Clean();
            t.Description = r.Description.NullIfEmpty();
        });
    }
}
