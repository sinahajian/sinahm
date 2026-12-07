using SinaHM.Application.Common.Validation;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Languages;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;

namespace SinaHM.Application.Features.Languages.Commands;

internal sealed class LanguageWriter : IEntityWriter<Language, SaveLanguageRequest>
{
    public Task ApplyAsync(Language entity, SaveLanguageRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        v.Required(request.Name, nameof(request.Name));
        var level = v.RequiredEnum<LanguageLevel>(request.Level, nameof(request.Level));
        v.ThrowIfInvalid();

        entity.Name = request.Name.Clean();
        entity.Level = level;
        entity.Certificate = request.Certificate.NullIfEmpty();
        entity.ApplyOrdering(request);
        return Task.CompletedTask;
    }
}
