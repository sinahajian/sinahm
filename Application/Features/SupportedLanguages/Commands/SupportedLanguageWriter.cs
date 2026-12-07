using SinaHM.Application.Common.Validation;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.SupportedLanguages;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.SupportedLanguages.Commands;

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
        var code = SupportedLanguage.NormalizeCode(request.Code);
        v.Required(code, nameof(request.Code));
        v.Required(request.Name, nameof(request.Name));

        var all = await languages.GetAllAsync(includeHidden: true, cancellationToken);
        if (code.Length > 0 && all.Any(l => l.Id != entity.Id && l.Code == code))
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
            // Both language handlers wrap this save and the final save in one transaction.
            // Save the old flag first to satisfy the unique default-language index.
            var oldDefault = await languages.GetByIdAsync(currentDefault.Id, cancellationToken);
            oldDefault!.IsDefault = false;
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        entity.Code = code;
        entity.Name = request.Name.Clean();
        entity.NativeName = request.NativeName.Clean();
        entity.IsDefault = request.IsDefault;
        entity.IsEnabled = request.IsEnabled;
        entity.IsRtl = request.IsRtl;
        entity.ApplyOrdering(request);
    }
}
