using SinaHM.Application.Common.Validation;
using SinaHM.Application.Common.Writing;
using SinaHM.Contracts.Contacts;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Enums;

namespace SinaHM.Application.Features.Contacts.Commands;

internal sealed class ContactWriter : IEntityWriter<Contact, SaveContactRequest>
{
    public Task ApplyAsync(Contact entity, SaveContactRequest request, CancellationToken cancellationToken)
    {
        var v = new ValidationBuilder();
        var type = v.RequiredEnum<ContactType>(request.Type, nameof(request.Type));
        v.Required(request.Value, nameof(request.Value));
        v.ThrowIfInvalid();

        entity.Type = type;
        entity.Value = request.Value.Clean();
        entity.Url = request.Url.NullIfEmpty();
        entity.ApplyOrdering(request);
        return Task.CompletedTask;
    }
}
