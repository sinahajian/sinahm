using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Languages;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.Enums;

namespace sinahm.Application.Features.Languages.Commands;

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
