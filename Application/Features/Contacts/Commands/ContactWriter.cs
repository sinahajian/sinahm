using sinahm.Application.Common.Validation;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Contacts;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.Enums;

namespace sinahm.Application.Features.Contacts.Commands;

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
