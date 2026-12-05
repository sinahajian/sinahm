using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Common.Writing;
using sinahm.Contracts.Contacts;
using sinahm.Domain.Interfaces;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Application.Features.Contacts.Commands;

/// <summary>Creates a contact. Returns the new id.</summary>
public sealed record CreateContactCommand(SaveContactRequest Request) : ICommand<int>;

internal sealed class CreateContactCommandHandler(
    IContactRepository repository,
    IEntityWriter<Contact, SaveContactRequest> writer,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateContactCommand, int>
{
    public async Task<int> HandleAsync(CreateContactCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new Contact();
        await writer.ApplyAsync(entity, command.Request, cancellationToken);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
