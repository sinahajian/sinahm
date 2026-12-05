using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.SupportedLanguages;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.SupportedLanguages.Commands;

/// <summary>
/// Rules: unique code; exactly one default language; the default must be enabled;
/// the first language must be the default. Making a language the default
/// automatically removes the default flag from the old one.
/// </summary>
internal sealed class SupportedLanguageWriter(ISupportedLanguageRepository languages, IUnitOfWork unitOfWork)
    : IEntityWriter<SupportedLanguage, SaveSupportedLanguageRequest>
{
    public async Task ApplyAsync(SupportedLanguage entity, SaveSupportedLanguageRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        var code = request.Code.Clean().ToLowerInvariant();
        v.Required(code, nameof(request.Code));
        v.Required(request.Name, nameof(request.Name));

        var all = await languages.GetAllAsync(includeHidden: true, cancellationToken);
        if (code.Length > 0 && all.Any(l => l.Id != entity.Id && l.NormalizedCode == code))
            v.Add(nameof(request.Code), $"Language '{code}' already exists.");

        var currentDefault = all.FirstOrDefault(l => l.IsDefault);
        if (request.IsDefault && !request.IsEnabled)
            v.Add(nameof(request.IsEnabled), "The default language must be enabled.");
        if (entity.IsDefault && !request.IsDefault)
            v.Add(nameof(request.IsDefault), "To change the default, make another language the default.");
        if (currentDefault is null && !request.IsDefault)
            v.Add(nameof(request.IsDefault), "The first language must be the default.");
        v.ThrowIfInvalid();

        if (request.IsDefault && currentDefault is not null && currentDefault.Id != entity.Id)
        {
            // The database allows only one default, so switch the old one off first.
            var oldDefault = await languages.GetByIdAsync(currentDefault.Id, cancellationToken);
            oldDefault!.IsDefault = false;
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        entity.NormalizedCode = code;
        entity.Name = request.Name.Clean();
        entity.NativeName = request.NativeName.Clean();
        entity.IsDefault = request.IsDefault;
        entity.IsEnabled = request.IsEnabled;
        entity.IsRtl = request.IsRtl;
        entity.ApplyOrdering(request);
    }
}
